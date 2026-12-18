// Практикалық жұмыс №15
// 4-практикалық жұмыс. Дәрігерлердің жұмыс жүктемесін есептеу
// Мақсаты: Емхана дәрігерлерінің қабылдаған пациенттер санын анықтау.
// LINQ операторлары: GroupBy(), Count(), Max(), OrderByDescending()
//
// Мәліметтер SQLite деректер қорында (clinic.db) екі жеке кестеде сақталады:
//   Doctors  — дәрігерлер (бір күнде қабылдай алатын пациент лимитімен)
//   Patients — пациенттер (DoctorId арқылы дәрігерге байланысқан)
// Нәтижелер кесте түрінде шығарылады.
// Әр сұраныс Query Syntax және Method Syntax тәсілдерімен жазылған.

using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Practical15_Task4;
using Practical15_Task4.Data;
using Practical15_Task4.Models;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        using (var db = new ClinicContext())
            SeedData.Initialize(db);

        while (true)
        {
            ShowMenu();
            string choice = Console.ReadLine();
            if (choice == null) return;          // енгізу аяқталса — шығу
            Console.WriteLine();

            using var db = new ClinicContext();
            switch (choice.Trim())
            {
                case "1": DoctorPatientCount(db); break;
                case "2": TopDoctor(db); break;
                case "3": DoctorsMoreThanTwo(db); break;
                case "4": SortByWorkload(db); break;
                case "5": DoctorsMoreThanN(db); break;
                case "6": PatientsOfDoctor(db); break;
                case "7": WorkloadStatistics(db); break;
                case "8": DailySchedule(db); break;
                case "9": RegisterPatient(db); break;
                case "10": ShowAllPatients(db); break;
                case "11": RegisterDoctor(db); break;
                case "12": ShowAllDoctors(db); break;
                case "13": DeletePatient(db); break;
                case "0":
                    Console.WriteLine("Бағдарлама аяқталды. Сау болыңыз!");
                    return;
                default:
                    Console.WriteLine("Қате таңдау! 0–13 аралығындағы санды енгізіңіз.");
                    break;
            }

            Console.WriteLine("\nЖалғастыру үшін Enter басыңыз...");
            if (Console.ReadLine() == null) return;
        }
    }

    static void ShowMenu()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
        Console.WriteLine("=====================================================");
        Console.WriteLine(" ДӘРІГЕРЛЕРДІҢ ЖҰМЫС ЖҮКТЕМЕСІН ЕСЕПТЕУ");
        Console.WriteLine("=====================================================");
        Console.WriteLine(" 1. Әр дәрігердің пациенттер саны және қабылдау журналы");
        Console.WriteLine(" 2. Ең көп пациент қабылдаған дәрігер");
        Console.WriteLine(" 3. Пациент саны 2-ден жоғары дәрігерлер");
        Console.WriteLine(" 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау");
        Console.WriteLine(" 5. Пациент саны N-нен жоғары дәрігерлер");
        Console.WriteLine(" 6. Дәрігердің толық жұмысы (мысалы, Серік дәрігер)");
        Console.WriteLine(" 7. Жұмыс жүктемесі бойынша статистика");
        Console.WriteLine(" 8. Күндер бойынша қабылдау кестесі (лимит, бос орын)");
        Console.WriteLine(" ---- Деректер қоры ----");
        Console.WriteLine(" 9. Жаңа пациент тіркеу");
        Console.WriteLine(" 10. Пациенттер кестесі (Patients)");
        Console.WriteLine(" 11. Жаңа дәрігер тіркеу");
        Console.WriteLine(" 12. Дәрігерлер кестесі (Doctors)");
        Console.WriteLine(" 13. Пациентті өшіру");
        Console.WriteLine(" 0. Бағдарламадан шығу");
        Console.WriteLine("-----------------------------------------------------");
        Console.Write(" Тапсырма нөмірін таңдаңыз: ");
    }

    // 1. Әр дәрігердің қабылдаған пациенттер саны — Join, GroupBy(), Count()
    static void DoctorPatientCount(ClinicContext db)
    {
        Console.WriteLine("--- 1. Әр дәрігердің қабылдаған пациенттер саны ---\n");

        // Query Syntax: Patients пен Doctors кестелерін байланыстырып топтаймыз
        var query =
            from p in db.Patients
            join d in db.Doctors on p.DoctorId equals d.Id
            group p by new { d.FullName, d.Specialization } into g
            orderby g.Count() descending, g.Key.FullName
            select new { g.Key.FullName, g.Key.Specialization, Count = g.Count() };

        Table.Print("[Query Syntax]",
            new[] { "Дәрігер", "Мамандығы", "Пациент саны" },
            query.ToList().Select(d => new object[] { d.FullName, d.Specialization, d.Count }));

        // Method Syntax: навигациялық қасиет (p.Doctor) арқылы
        var method = db.Patients
            .GroupBy(p => p.Doctor.FullName)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .OrderByDescending(d => d.Count).ThenBy(d => d.Doctor)
            .ToList();

        Table.Print("\n[Method Syntax]",
            new[] { "Дәрігер", "Пациент саны" },
            method.Select(d => new object[] { d.Doctor, d.Count }));

        Console.WriteLine();
        PrintDoctorJournal(db);
    }

    // Әр дәрігер кімді, қай күні, сағат нешеде қабылдағанын кесте түрінде шығару
    static void PrintDoctorJournal(ClinicContext db)
    {
        Console.WriteLine("=== Әр дәрігердің қабылдау журналы ===");

        // Query Syntax: әр дәрігердің пациенттерін күні бойынша аламыз
        var journal =
            from d in db.Doctors
            orderby d.Patients.Count() descending, d.FullName
            select new
            {
                d.FullName,
                d.Specialization,
                Visits = (from p in d.Patients
                          orderby p.VisitDate
                          select new { p.FullName, p.Age, p.Diagnosis, p.VisitDate, p.IsHospitalized })
                         .ToList()
            };

        foreach (var d in journal.ToList())
        {
            Console.WriteLine();
            int i = 1;
            Table.Print($"{d.FullName} ({d.Specialization}) — барлығы {d.Visits.Count} пациент",
                new[] { "№", "Күні", "Апта күні", "Уақыты", "Пациент", "Диагнозы", "Түрі" },
                d.Visits.Select(v => new object[]
                {
                    i++, v.VisitDate.ToString("dd.MM.yyyy"), WeekDay(v.VisitDate), v.VisitDate.ToString("HH:mm"),
                    v.FullName, v.Diagnosis, v.IsHospitalized ? "стационар" : "амбулатория"
                }));
        }
    }

    // 2. Ең көп пациент қабылдаған дәрігер — Max(), OrderByDescending()
    static void TopDoctor(ClinicContext db)
    {
        Console.WriteLine("--- 2. Ең көп пациент қабылдаған дәрігер ---\n");

        var load = db.Patients
            .GroupBy(p => p.Doctor.FullName)
            .Select(g => new { Doctor = g.Key, Count = g.Count() });

        if (!load.Any()) { Console.WriteLine("  Пациенттер жоқ."); return; }
        int max = load.Max(d => d.Count);

        // Query Syntax — максимумға тең барлық дәрігерлер
        var query =
            from d in load
            where d.Count == max
            select d;

        Table.Print($"[Query Syntax] Максималды жүктеме (Max): {max} пациент",
            new[] { "Дәрігер", "Пациент саны" },
            query.ToList().Select(d => new object[] { d.Doctor, d.Count }));

        // Method Syntax — бірінші орындағы дәрігер
        var top = load.OrderByDescending(d => d.Count).ThenBy(d => d.Doctor).FirstOrDefault();
        Console.WriteLine($"\n[Method Syntax] {top?.Doctor} — {top?.Count} пациент");
    }

    // 3. Пациент саны 2-ден жоғары дәрігерлер — GroupBy(), Where(), Count()
    static void DoctorsMoreThanTwo(ClinicContext db)
    {
        Console.WriteLine("--- 3. Пациент саны 2-ден жоғары дәрігерлер ---\n");
        PrintDoctorsAbove(db, 2);
    }

    // 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау — OrderByDescending()
    static void SortByWorkload(ClinicContext db)
    {
        Console.WriteLine("--- 4. Жұмыс жүктемесі бойынша сұрыптау (кему ретімен) ---\n");

        // Query Syntax
        var query =
            from p in db.Patients
            join d in db.Doctors on p.DoctorId equals d.Id
            group p by d.FullName into g
            orderby g.Count() descending, g.Key
            select new { Doctor = g.Key, Count = g.Count() };

        int i = 1;
        Table.Print("[Query Syntax]",
            new[] { "Орны", "Дәрігер", "Пациент саны" },
            query.ToList().Select(d => new object[] { i++, d.Doctor, d.Count }));

        // Method Syntax
        var method = db.Patients
            .GroupBy(p => p.Doctor.FullName)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.Doctor)
            .ToList();

        i = 1;
        Table.Print("\n[Method Syntax]",
            new[] { "Орны", "Дәрігер", "Пациент саны" },
            method.Select(d => new object[] { i++, d.Doctor, d.Count }));
    }

    // 5. Пайдаланушы енгізген N саннан көп пациенті бар дәрігерлер
    static void DoctorsMoreThanN(ClinicContext db)
    {
        Console.Write("N санын енгізіңіз: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
        {
            Console.WriteLine("Қате! Теріс емес бүтін сан енгізіңіз.");
            return;
        }
        Console.WriteLine($"--- 5. Пациент саны {n}-ден жоғары дәрігерлер ---\n");
        PrintDoctorsAbove(db, n);
    }

    static void PrintDoctorsAbove(ClinicContext db, int n)
    {
        // Query Syntax
        var query =
            from p in db.Patients
            group p by p.Doctor.FullName into g
            where g.Count() > n
            select new { Doctor = g.Key, Count = g.Count() };

        // Method Syntax
        var method = db.Patients
            .GroupBy(p => p.Doctor.FullName)
            .Where(g => g.Count() > n)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .ToList();

        Console.WriteLine($"[Query Syntax]  табылды: {query.Count()}");
        Console.WriteLine($"[Method Syntax] табылды: {method.Count}");
        Table.Print(null,
            new[] { "Дәрігер", "Пациент саны" },
            method.Select(d => new object[] { d.Doctor, d.Count }));
    }

    // 6. Дәрігердің толық жұмысы: профилі, журналы, күндер, диагноздар, қорытынды
    static void PatientsOfDoctor(ClinicContext db)
    {
        var doctor = ChooseDoctor(db);
        if (doctor == null) return;

        Console.WriteLine();
        Console.WriteLine($"=========== {doctor.FullName.ToUpper()} — ТОЛЫҚ ЖҰМЫС ЕСЕБІ ===========\n");

        // 1) Дәрігер туралы мәлімет (Doctors кестесінен)
        Table.Print("1. Дәрігер туралы мәлімет",
            new[] { "Id", "Аты-жөні", "Мамандығы", "Өтілі (жыл)", "Күндік лимит" },
            new List<object[]> { new object[]
                { doctor.Id, doctor.FullName, doctor.Specialization, doctor.Experience, doctor.MaxPatientsPerDay } });

        // 2) Барлық қабылдаулар — Query Syntax: Where(), OrderBy()
        var visits =
            (from p in db.Patients
             where p.DoctorId == doctor.Id
             orderby p.VisitDate
             select p).ToList();

        if (visits.Count == 0)
        {
            Console.WriteLine("\nБұл дәрігерде әзірге қабылдау болған жоқ.");
            return;
        }

        int i = 1;
        Console.WriteLine();
        Table.Print($"2. Қабылдау журналы — барлығы {visits.Count} пациент",
            new[] { "№", "Күні", "Апта күні", "Уақыты", "Пациент", "Жасы", "Жынысы", "Диагнозы", "Бөлімше", "Түрі" },
            visits.Select(p => new object[]
            {
                i++, p.VisitDate.ToString("dd.MM.yyyy"), WeekDay(p.VisitDate), p.VisitDate.ToString("HH:mm"),
                p.FullName, p.Age, p.Gender, p.Diagnosis, p.Department,
                p.IsHospitalized ? "стационар" : "амбулатория"
            }));

        // 3) Күндер бойынша — Method Syntax: GroupBy(), Count()
        var days = db.Patients
            .Where(p => p.DoctorId == doctor.Id)
            .GroupBy(p => p.VisitDate.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .OrderBy(x => x.Day)
            .ToList();

        Console.WriteLine();
        Table.Print("3. Күндер бойынша жұмыс (бір күнде қанша пациент қабылдады)",
            new[] { "Күні", "Апта күні", "Қабылданды", "Күндік лимит", "Бос орын", "Толуы" },
            days.Select(d => new object[]
            {
                d.Day.ToString("dd.MM.yyyy"), WeekDay(d.Day), d.Count, doctor.MaxPatientsPerDay,
                Math.Max(0, doctor.MaxPatientsPerDay - d.Count),
                (100.0 * d.Count / doctor.MaxPatientsPerDay).ToString("F0") + "%"
            }));

        // 4) Диагноздар бойынша — Query Syntax: group by, orderby descending
        var diagnoses =
            (from p in db.Patients
             where p.DoctorId == doctor.Id
             group p by p.Diagnosis into g
             orderby g.Count() descending, g.Key
             select new { Diagnosis = g.Key, Count = g.Count(), Hosp = g.Count(x => x.IsHospitalized) })
            .ToList();

        Console.WriteLine();
        Table.Print("4. Диагноздар бойынша",
            new[] { "Диагнозы", "Пациент саны", "Оның ішінде стационар" },
            diagnoses.Select(d => new object[] { d.Diagnosis, d.Count, d.Hosp }));

        // 5) Қорытынды көрсеткіштер — Count(), Average(), Min(), Max()
        int clinicTotal = db.Patients.Count();
        var ranking = db.Patients
            .GroupBy(p => p.DoctorId)
            .Select(g => new { DoctorId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();
        int rank = ranking.FindIndex(x => x.DoctorId == doctor.Id) + 1;

        Console.WriteLine();
        Table.Print("5. Қорытынды",
            new[] { "Көрсеткіш", "Мәні" },
            new List<object[]>
            {
                new object[] { "Барлық пациент", visits.Count },
                new object[] { "Стационар / амбулатория",
                               $"{visits.Count(p => p.IsHospitalized)} / {visits.Count(p => !p.IsHospitalized)}" },
                new object[] { "Ер / әйел",
                               $"{visits.Count(p => p.Gender == "Ер")} / {visits.Count(p => p.Gender == "Әйел")}" },
                new object[] { "Пациенттердің орташа жасы", visits.Average(p => p.Age).ToString("F1") },
                new object[] { "Ең жас / ең үлкен пациент", $"{visits.Min(p => p.Age)} / {visits.Max(p => p.Age)} жас" },
                new object[] { "Жұмыс істеген күн саны", days.Count },
                new object[] { "Күніне орташа пациент", ((double)visits.Count / days.Count).ToString("F1") },
                new object[] { "Ең көп қабылдаған күні",
                               $"{days.OrderByDescending(d => d.Count).First().Day:dd.MM.yyyy} ({days.Max(d => d.Count)} пациент)" },
                new object[] { "Алғашқы қабылдау", visits.First().VisitDate.ToString("dd.MM.yyyy HH:mm") },
                new object[] { "Соңғы қабылдау", visits.Last().VisitDate.ToString("dd.MM.yyyy HH:mm") },
                new object[] { "Емханадағы үлесі", (100.0 * visits.Count / clinicTotal).ToString("F0") + "%" },
                new object[] { "Жүктеме бойынша орны", $"{rank} / {db.Doctors.Count()}" }
            });
    }

    // 7. Жұмыс жүктемесі бойынша статистика — Count(), Average(), Max(), Min()
    static void WorkloadStatistics(ClinicContext db)
    {
        Console.WriteLine("--- 7. Жұмыс жүктемесі бойынша статистика ---\n");

        var load = db.Doctors
            .Select(d => new
            {
                d.FullName,
                d.Specialization,
                d.MaxPatientsPerDay,
                Count = d.Patients.Count(),
                Hospitalized = d.Patients.Count(p => p.IsHospitalized),
                Days = d.Patients.Select(p => p.VisitDate.Date).Distinct().Count()
            })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.FullName)
            .ToList();

        int total = db.Patients.Count();
        if (load.Count == 0) { Console.WriteLine("  Дәрігерлер жоқ."); return; }

        Table.Print("Жалпы көрсеткіштер",
            new[] { "Көрсеткіш", "Мәні" },
            new List<object[]>
            {
                new object[] { "Барлық пациент (Count)", total },
                new object[] { "Дәрігерлер саны", load.Count },
                new object[] { "Орташа жүктеме (Average)", load.Average(d => d.Count).ToString("F1") },
                new object[] { "Ең үлкен жүктеме (Max)", load.Max(d => d.Count) },
                new object[] { "Ең аз жүктеме (Min)", load.Min(d => d.Count) }
            });

        Console.WriteLine();
        Table.Print("Дәрігерлер бойынша",
            new[] { "Дәрігер", "Мамандығы", "Пациент", "Үлесі", "Стационар", "Жұмыс күні", "Күніне орташа", "Күндік лимит" },
            load.Select(d => new object[]
            {
                d.FullName, d.Specialization, d.Count,
                (total == 0 ? 0 : 100.0 * d.Count / total).ToString("F0") + "%",
                d.Hospitalized, d.Days,
                (d.Days == 0 ? 0 : (double)d.Count / d.Days).ToString("F1"),
                d.MaxPatientsPerDay
            }));
    }

    // 8. Күндер бойынша қабылдау кестесі: бір күнде қанша пациент қабылданды, лимит, бос орын
    static void DailySchedule(ClinicContext db)
    {
        Console.WriteLine("--- 8. Күндер бойынша қабылдау кестесі ---");
        Console.Write("Күнді енгізіңіз (кк.аа.жжжж, бос қалдырсаңыз — барлық күндер): ");
        string text = (Console.ReadLine() ?? "").Trim();
        DateTime? day = null;
        if (text.Length > 0)
        {
            if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var d))
            {
                Console.WriteLine("Күн форматы қате! Мысалы: 05.12.2026");
                return;
            }
            day = d;
        }

        // Query Syntax: күн және дәрігер бойынша топтау
        var query =
            from p in db.Patients
            join d in db.Doctors on p.DoctorId equals d.Id
            where day == null || p.VisitDate.Date == day
            group p by new { Day = p.VisitDate.Date, d.FullName, d.MaxPatientsPerDay } into g
            orderby g.Key.Day, g.Key.FullName
            select new
            {
                g.Key.Day,
                Doctor = g.Key.FullName,
                Limit = g.Key.MaxPatientsPerDay,
                Count = g.Count()
            };

        var rows = query.ToList();
        Console.WriteLine();
        Table.Print(day == null ? "Барлық күндер" : $"{day:dd.MM.yyyy} ({WeekDay(day.Value)})",
            new[] { "Күні", "Апта күні", "Дәрігер", "Қабылданды", "Күндік лимит", "Бос орын", "Толуы", "Күйі" },
            rows.Select(r => new object[]
            {
                r.Day.ToString("dd.MM.yyyy"), WeekDay(r.Day), r.Doctor, r.Count, r.Limit,
                Math.Max(0, r.Limit - r.Count),
                (100.0 * r.Count / r.Limit).ToString("F0") + "%",
                r.Count >= r.Limit ? "толды" : "орын бар"
            }));

        // Method Syntax: әр күні барлығы қанша пациент қабылданды
        var perDay = db.Patients
            .Where(p => day == null || p.VisitDate.Date == day)
            .GroupBy(p => p.VisitDate.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .OrderBy(x => x.Day)
            .ToList();

        Console.WriteLine();
        Table.Print("Әр күні барлығы",
            new[] { "Күні", "Апта күні", "Пациент саны" },
            perDay.Select(x => new object[] { x.Day.ToString("dd.MM.yyyy"), WeekDay(x.Day), x.Count }),
            perDay.Count > 0
                ? $"Ең көп қабылдау болған күн: {perDay.OrderByDescending(x => x.Count).First().Day:dd.MM.yyyy} " +
                  $"({perDay.Max(x => x.Count)} пациент)"
                : null);
    }

    // 9. Жаңа пациент тіркеу — лимитті тексеріп, деректер қорына жазу
    static void RegisterPatient(ClinicContext db)
    {
        Console.WriteLine("--- 9. Жаңа пациент тіркеу ---");

        string fullName = ReadText("Аты-жөні: ");
        if (fullName == null) return;

        int age = ReadInt("Жасы (0–120): ", 0, 120);
        if (age < 0) return;

        Console.WriteLine("Жынысы: 1. Ер   2. Әйел");
        int g = ReadInt("Таңдаңыз: ", 1, 2);
        if (g < 0) return;

        string diagnosis = ReadText("Диагнозы: ");
        if (diagnosis == null) return;

        string department = ChooseOrType("Бөлімше",
            db.Patients.Select(p => p.Department).Distinct().OrderBy(x => x).ToList());
        if (department == null) return;

        var doctor = ChooseDoctor(db);
        if (doctor == null) return;

        Console.Write("Қабылдау күні мен уақыты (кк.аа.жжжж сс:мм, бос қалдырсаңыз — қазір): ");
        string dateText = (Console.ReadLine() ?? "").Trim();
        DateTime now = DateTime.Now;
        DateTime visitDate = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
        if (dateText.Length > 0 &&
            !DateTime.TryParseExact(dateText, new[] { "dd.MM.yyyy HH:mm", "dd.MM.yyyy H:mm", "dd.MM.yyyy" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out visitDate))
        {
            Console.WriteLine("Күн форматы қате! Мысалы: 10.12.2026 14:30. Тіркеу тоқтатылды.");
            return;
        }

        // Дәрігердің сол күнгі лимитін тексеру — Count()
        int dayCount = db.Patients.Count(p => p.DoctorId == doctor.Id && p.VisitDate.Date == visitDate.Date);
        if (dayCount >= doctor.MaxPatientsPerDay)
        {
            Console.WriteLine($"{doctor.FullName} {visitDate:dd.MM.yyyy} күні {dayCount} пациент қабылдаған — " +
                              $"күндік лимит ({doctor.MaxPatientsPerDay}) толды! Басқа күнді таңдаңыз.");
            return;
        }

        // Сол уақытта дәрігердің басқа пациенті бар ма — Any()
        if (db.Patients.Any(p => p.DoctorId == doctor.Id && p.VisitDate == visitDate))
        {
            Console.WriteLine($"{visitDate:dd.MM.yyyy HH:mm} уақыты бос емес! Басқа уақытты таңдаңыз.");
            return;
        }

        Console.WriteLine("Ауруханаға жатқызылды ма? 1. Иә   2. Жоқ");
        int h = ReadInt("Таңдаңыз: ", 1, 2);
        if (h < 0) return;

        var patient = new Patient
        {
            FullName = fullName, Age = age, Gender = g == 1 ? "Ер" : "Әйел",
            Diagnosis = diagnosis, Department = department, VisitDate = visitDate,
            DoctorId = doctor.Id, IsHospitalized = h == 1
        };
        db.Patients.Add(patient);
        db.SaveChanges();                       // деректер қорына сақтау

        Console.WriteLine();
        Table.Print("Пациент деректер қорына сақталды:",
            new[] { "Id", "Аты-жөні", "Жасы", "Жынысы", "Диагнозы", "Дәрігер", "Күні мен уақыты", "Түрі" },
            new List<object[]> { new object[] {
                patient.Id, patient.FullName, patient.Age, patient.Gender, patient.Diagnosis, doctor.FullName,
                patient.VisitDate.ToString("dd.MM.yyyy HH:mm"), patient.IsHospitalized ? "стационар" : "амбулатория" } },
            $"{doctor.FullName}: {visitDate:dd.MM.yyyy} күні {dayCount + 1}/{doctor.MaxPatientsPerDay} орын толды, " +
            $"бос орын — {doctor.MaxPatientsPerDay - dayCount - 1}");
    }

    // 10. Пациенттер кестесі — Include (Join), OrderBy()
    static void ShowAllPatients(ClinicContext db)
    {
        // Query Syntax
        var query =
            from p in db.Patients.Include(p => p.Doctor)
            orderby p.Id
            select p;

        var list = query.ToList();
        Table.Print($"--- 10. Пациенттер кестесі (Patients) — {list.Count} жазба ---",
            new[] { "Id", "Аты-жөні", "Жасы", "Жынысы", "Диагнозы", "Бөлімше", "Дәрігер", "Күні мен уақыты", "Түрі" },
            list.Select(p => new object[]
            {
                p.Id, p.FullName, p.Age, p.Gender, p.Diagnosis, p.Department, p.Doctor.FullName,
                p.VisitDate.ToString("dd.MM.yyyy HH:mm"), p.IsHospitalized ? "стационар" : "амбулатория"
            }));
    }

    // 11. Жаңа дәрігер тіркеу
    static void RegisterDoctor(ClinicContext db)
    {
        Console.WriteLine("--- 11. Жаңа дәрігер тіркеу ---");

        string fullName = ReadText("Аты-жөні (мысалы: Нұрланова дәрігер): ");
        if (fullName == null) return;

        if (db.Doctors.Any(d => d.FullName == fullName))
        {
            Console.WriteLine("Мұндай дәрігер бұрыннан бар!");
            return;
        }

        string specialization = ReadText("Мамандығы: ");
        if (specialization == null) return;

        int experience = ReadInt("Жұмыс өтілі (жыл, 0–60): ", 0, 60);
        if (experience < 0) return;

        int limit = ReadInt("Бір күнде қабылдай алатын пациент саны (1–50): ", 1, 50);
        if (limit < 0) return;

        var doctor = new Doctor
        {
            FullName = fullName, Specialization = specialization,
            Experience = experience, MaxPatientsPerDay = limit
        };
        db.Doctors.Add(doctor);
        db.SaveChanges();

        Console.WriteLine($"Дәрігер деректер қорына сақталды! Id = {doctor.Id}");
    }

    // 12. Дәрігерлер кестесі — GroupJoin арқылы пациенттер санымен
    static void ShowAllDoctors(ClinicContext db)
    {
        // Query Syntax
        var query =
            from d in db.Doctors
            orderby d.Id
            select new
            {
                d.Id, d.FullName, d.Specialization, d.Experience, d.MaxPatientsPerDay,
                Count = d.Patients.Count()
            };

        var list = query.ToList();
        Table.Print($"--- 12. Дәрігерлер кестесі (Doctors) — {list.Count} жазба ---",
            new[] { "Id", "Аты-жөні", "Мамандығы", "Өтілі (жыл)", "Күндік лимит", "Барлық пациент" },
            list.Select(d => new object[]
                { d.Id, d.FullName, d.Specialization, d.Experience, d.MaxPatientsPerDay, d.Count }));
    }

    // 13. Пациентті өшіру
    static void DeletePatient(ClinicContext db)
    {
        Console.WriteLine("--- 13. Пациентті өшіру ---");
        int id = ReadInt("Өшірілетін пациенттің Id-і: ", 1, int.MaxValue);
        if (id < 0) return;

        // FirstOrDefault() — Id бойынша іздеу
        var patient = db.Patients.FirstOrDefault(p => p.Id == id);
        if (patient == null)
        {
            Console.WriteLine("Мұндай Id-мен пациент табылмады.");
            return;
        }

        Console.WriteLine($"{patient.FullName} өшірілсін бе? 1. Иә   2. Жоқ");
        if (ReadInt("Таңдаңыз: ", 1, 2) != 1) { Console.WriteLine("Өшіру тоқтатылды."); return; }

        db.Patients.Remove(patient);
        db.SaveChanges();
        Console.WriteLine("Пациент деректер қорынан өшірілді.");
    }

    // --- Көмекші әдістер ---

    static string WeekDay(DateTime date) => date.DayOfWeek switch
    {
        DayOfWeek.Monday => "Дүйсенбі",
        DayOfWeek.Tuesday => "Сейсенбі",
        DayOfWeek.Wednesday => "Сәрсенбі",
        DayOfWeek.Thursday => "Бейсенбі",
        DayOfWeek.Friday => "Жұма",
        DayOfWeek.Saturday => "Сенбі",
        _ => "Жексенбі"
    };

    static Doctor ChooseDoctor(ClinicContext db)
    {
        var doctors = db.Doctors.OrderBy(d => d.Id).ToList();
        if (doctors.Count == 0) { Console.WriteLine("Дәрігерлер жоқ. Алдымен дәрігер тіркеңіз."); return null; }

        Console.WriteLine("Дәрігерлер:");
        for (int k = 0; k < doctors.Count; k++)
            Console.WriteLine($"  {k + 1}. {doctors[k].FullName} ({doctors[k].Specialization}, " +
                              $"күніне {doctors[k].MaxPatientsPerDay} пациент)");
        Console.Write("Дәрігер нөмірін немесе тегін енгізіңіз: ");
        string input = (Console.ReadLine() ?? "").Trim();

        var doctor = int.TryParse(input, out int idx) && idx >= 1 && idx <= doctors.Count
            ? doctors[idx - 1]
            : doctors.FirstOrDefault(d => input.Length > 0 &&
                                          d.FullName.StartsWith(input, StringComparison.OrdinalIgnoreCase));
        if (doctor == null) Console.WriteLine("Мұндай дәрігер табылмады.");
        return doctor;
    }

    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = (Console.ReadLine() ?? "").Trim();
        if (text.Length == 0)
        {
            Console.WriteLine("Бос болмауы керек! Әрекет тоқтатылды.");
            return null;
        }
        return text;
    }

    static int ReadInt(string prompt, int min, int max)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int n) && n >= min && n <= max)
            return n;
        Console.WriteLine("Қате сан енгізілді! Әрекет тоқтатылды.");
        return -1;
    }

    // Тізімнен нөмірмен таңдау немесе жаңа мән жазу
    static string ChooseOrType(string title, List<string> options)
    {
        Console.WriteLine($"{title}:");
        for (int k = 0; k < options.Count; k++)
            Console.WriteLine($"  {k + 1}. {options[k]}");
        Console.Write($"Нөмірін таңдаңыз немесе жаңа {title.ToLower()} атауын жазыңыз: ");
        string input = (Console.ReadLine() ?? "").Trim();
        if (int.TryParse(input, out int i) && i >= 1 && i <= options.Count)
            return options[i - 1];
        if (input.Length == 0)
        {
            Console.WriteLine("Бос болмауы керек! Әрекет тоқтатылды.");
            return null;
        }
        return input;
    }
}
