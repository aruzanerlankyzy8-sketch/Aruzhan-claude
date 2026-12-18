// Практикалық жұмыс №15
// 4-практикалық жұмыс. Дәрігерлердің жұмыс жүктемесін есептеу
// Мақсаты: Емхана дәрігерлерінің қабылдаған пациенттер санын анықтау.
// LINQ операторлары: GroupBy(), Count(), Max(), OrderByDescending()
//
// Мәліметтер SQLite деректер қорында (clinic.db) екі жеке кестеде сақталады:
//   Doctors  — дәрігерлер
//   Patients — пациенттер (DoctorId арқылы дәрігерге байланысқан)
// Әр сұраныс Query Syntax және Method Syntax тәсілдерімен жазылған.

using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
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
                case "8": RegisterPatient(db); break;
                case "9": ShowAllPatients(db); break;
                case "10": RegisterDoctor(db); break;
                case "11": ShowAllDoctors(db); break;
                case "12": DeletePatient(db); break;
                case "0":
                    Console.WriteLine("Бағдарлама аяқталды. Сау болыңыз!");
                    return;
                default:
                    Console.WriteLine("Қате таңдау! 0–12 аралығындағы санды енгізіңіз.");
                    break;
            }

            Console.WriteLine("\nЖалғастыру үшін Enter басыңыз...");
            if (Console.ReadLine() == null) return;
        }
    }

    static void ShowMenu()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
        Console.WriteLine("=============================================");
        Console.WriteLine(" ДӘРІГЕРЛЕРДІҢ ЖҰМЫС ЖҮКТЕМЕСІН ЕСЕПТЕУ");
        Console.WriteLine("=============================================");
        Console.WriteLine(" 1. Әр дәрігердің пациенттер саны және қабылдау журналы");
        Console.WriteLine(" 2. Ең көп пациент қабылдаған дәрігер");
        Console.WriteLine(" 3. Пациент саны 2-ден жоғары дәрігерлер");
        Console.WriteLine(" 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау");
        Console.WriteLine(" 5. Пациент саны N-нен жоғары дәрігерлер");
        Console.WriteLine(" 6. Бір дәрігердің қабылдаулары (күні, уақыты)");
        Console.WriteLine(" 7. Жұмыс жүктемесі бойынша статистика");
        Console.WriteLine(" ---- Деректер қоры ----");
        Console.WriteLine(" 8. Жаңа пациент тіркеу");
        Console.WriteLine(" 9. Пациенттер кестесі");
        Console.WriteLine(" 10. Жаңа дәрігер тіркеу");
        Console.WriteLine(" 11. Дәрігерлер кестесі");
        Console.WriteLine(" 12. Пациентті өшіру");
        Console.WriteLine(" 0. Бағдарламадан шығу");
        Console.WriteLine("---------------------------------------------");
        Console.Write(" Тапсырма нөмірін таңдаңыз: ");
    }

    // 1. Әр дәрігердің қабылдаған пациенттер саны — Join, GroupBy(), Count()
    static void DoctorPatientCount(ClinicContext db)
    {
        Console.WriteLine("--- 1. Әр дәрігердің қабылдаған пациенттер саны ---");

        // Query Syntax: Patients пен Doctors кестелерін байланыстырып топтаймыз
        var query =
            from p in db.Patients
            join d in db.Doctors on p.DoctorId equals d.Id
            group p by d.FullName into g
            select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("[Query Syntax]");
        foreach (var d in query)
            Console.WriteLine($"  {d.Doctor,-20} — {d.Count} пациент");

        // Method Syntax: навигациялық қасиет (p.Doctor) арқылы
        var method = db.Patients
            .GroupBy(p => p.Doctor.FullName)
            .Select(g => new { Doctor = g.Key, Count = g.Count() });

        Console.WriteLine("[Method Syntax]");
        foreach (var d in method)
            Console.WriteLine($"  {d.Doctor,-20} — {d.Count} пациент");

        Console.WriteLine();
        PrintDoctorJournal(db);
    }

    // Әр дәрігер кімді, қай күні, сағат нешеде қабылдағанын толық шығару
    static void PrintDoctorJournal(ClinicContext db)
    {
        Console.WriteLine("=== Әр дәрігердің қабылдау журналы ===");

        // Query Syntax: Doctors кестесінен әр дәрігердің пациенттерін күні бойынша аламыз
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
            Console.WriteLine($"{d.FullName} ({d.Specialization}) — барлығы {d.Visits.Count} пациент қабылдаған");
            if (d.Visits.Count == 0)
            {
                Console.WriteLine("  Қабылдау болған жоқ.");
                continue;
            }
            Console.WriteLine($"  {"№",2}  {"Күні",-10}  {"Апта күні",-9}  {"Уақыты",-6}  {"Пациент",-18}  {"Диагнозы",-18}");
            int i = 1;
            foreach (var v in d.Visits)
                Console.WriteLine($"  {i++,2}  {v.VisitDate:dd.MM.yyyy}  {WeekDay(v.VisitDate),-9}  {v.VisitDate:HH:mm}   " +
                                  $"{v.FullName,-18}  {v.Diagnosis,-18}" + (v.IsHospitalized ? "  (стационар)" : ""));
            Console.WriteLine($"  Алғашқы қабылдау: {d.Visits.Min(v => v.VisitDate):dd.MM.yyyy HH:mm}, " +
                              $"соңғы қабылдау: {d.Visits.Max(v => v.VisitDate):dd.MM.yyyy HH:mm}");
        }
    }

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

    // 2. Ең көп пациент қабылдаған дәрігер — Max(), OrderByDescending()
    static void TopDoctor(ClinicContext db)
    {
        Console.WriteLine("--- 2. Ең көп пациент қабылдаған дәрігер ---");

        var load = db.Patients
            .GroupBy(p => p.Doctor.FullName)
            .Select(g => new { Doctor = g.Key, Count = g.Count() });

        if (!load.Any()) { Console.WriteLine("  Пациенттер жоқ."); return; }
        int max = load.Max(d => d.Count);

        // Query Syntax — максимумға тең барлық дәрігерлер
        var query =
            from d in load
            where d.Count == max
            select d.Doctor;

        Console.WriteLine($"[Query Syntax]  Максималды жүктеме: {max} пациент");
        foreach (var name in query)
            Console.WriteLine($"  {name}");

        // Method Syntax — бірінші орындағы дәрігер
        var top = load.OrderByDescending(d => d.Count).ThenBy(d => d.Doctor).FirstOrDefault();
        Console.WriteLine($"[Method Syntax] {top?.Doctor} — {top?.Count} пациент");
    }

    // 3. Пациент саны 2-ден жоғары дәрігерлер — GroupBy(), Where(), Count()
    static void DoctorsMoreThanTwo(ClinicContext db)
    {
        Console.WriteLine("--- 3. Пациент саны 2-ден жоғары дәрігерлер ---");
        PrintDoctorsAbove(db, 2);
    }

    // 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау — OrderByDescending()
    static void SortByWorkload(ClinicContext db)
    {
        Console.WriteLine("--- 4. Жұмыс жүктемесі бойынша сұрыптау (кему ретімен) ---");

        // Query Syntax
        var query =
            from p in db.Patients
            join d in db.Doctors on p.DoctorId equals d.Id
            group p by d.FullName into g
            orderby g.Count() descending, g.Key
            select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("[Query Syntax]");
        int i = 1;
        foreach (var d in query)
            Console.WriteLine($"  {i++}. {d.Doctor,-20} — {d.Count} пациент");

        // Method Syntax
        var method = db.Patients
            .GroupBy(p => p.Doctor.FullName)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.Doctor);

        Console.WriteLine("[Method Syntax]");
        i = 1;
        foreach (var d in method)
            Console.WriteLine($"  {i++}. {d.Doctor,-20} — {d.Count} пациент");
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
        Console.WriteLine($"--- 5. Пациент саны {n}-ден жоғары дәрігерлер ---");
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

        if (method.Any())
            foreach (var d in method)
                Console.WriteLine($"  {d.Doctor} — {d.Count} пациент");
        else
            Console.WriteLine($"  Пациент саны {n}-ден жоғары дәрігер жоқ.");
    }

    // 6. Таңдалған дәрігердің пациенттері — Where(), OrderBy()
    static void PatientsOfDoctor(ClinicContext db)
    {
        var doctor = ChooseDoctor(db);
        if (doctor == null) return;

        // Query Syntax
        var query =
            from p in db.Patients
            where p.DoctorId == doctor.Id
            orderby p.VisitDate
            select p;

        var list = query.ToList();
        Console.WriteLine($"--- 6. {doctor.FullName} ({doctor.Specialization}): {list.Count} пациент ---");
        int i = 1;
        foreach (var p in list)
            Console.WriteLine($"  {i++,2}. {p.VisitDate:dd.MM.yyyy} {WeekDay(p.VisitDate),-9} {p.VisitDate:HH:mm}  " +
                              $"{p.FullName,-18} {p.Age,3} жас  {p.Diagnosis,-18}" +
                              (p.IsHospitalized ? "  (стационар)" : ""));
    }

    // 7. Жұмыс жүктемесі бойынша статистика — GroupJoin, Count(), Average(), Max(), Min()
    static void WorkloadStatistics(ClinicContext db)
    {
        Console.WriteLine("--- 7. Жұмыс жүктемесі бойынша статистика ---");

        // GroupJoin — пациенті жоқ дәрігерлер де көрінеді
        var load = db.Doctors
            .Select(d => new
            {
                Doctor = d.FullName,
                d.Specialization,
                Count = d.Patients.Count(),
                Hospitalized = d.Patients.Count(p => p.IsHospitalized)
            })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.Doctor)
            .ToList();

        int total = db.Patients.Count();
        if (load.Count == 0) { Console.WriteLine("  Дәрігерлер жоқ."); return; }

        Console.WriteLine($"  Барлық пациент:          {total}");
        Console.WriteLine($"  Дәрігерлер саны:         {load.Count}");
        Console.WriteLine($"  Орташа жүктеме:          {load.Average(d => d.Count):F1} пациент");
        Console.WriteLine($"  Ең үлкен жүктеме (Max):  {load.Max(d => d.Count)}");
        Console.WriteLine($"  Ең аз жүктеме (Min):     {load.Min(d => d.Count)}");
        Console.WriteLine();
        Console.WriteLine($"  {"Дәрігер",-20} {"Мамандығы",-16} {"Пациент",7} {"Үлесі",6} {"Стационар",10}");
        foreach (var d in load)
            Console.WriteLine($"  {d.Doctor,-20} {d.Specialization,-16} {d.Count,7} " +
                              $"{(total == 0 ? 0 : 100.0 * d.Count / total),5:F0}% {d.Hospitalized,10}");
    }

    // 8. Жаңа пациент тіркеу — деректер қорына жазу
    static void RegisterPatient(ClinicContext db)
    {
        Console.WriteLine("--- 8. Жаңа пациент тіркеу ---");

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

        Console.WriteLine("Ауруханаға жатқызылды ма? 1. Иә   2. Жоқ");
        int h = ReadInt("Таңдаңыз: ", 1, 2);
        if (h < 0) return;

        // Бұрын тіркелген бе — Any()
        if (db.Patients.Any(p => p.FullName == fullName && p.VisitDate == visitDate))
        {
            Console.WriteLine("Бұл пациент осы күнге бұрын тіркелген!");
            return;
        }

        var patient = new Patient
        {
            FullName = fullName, Age = age, Gender = g == 1 ? "Ер" : "Әйел",
            Diagnosis = diagnosis, Department = department, VisitDate = visitDate,
            DoctorId = doctor.Id, IsHospitalized = h == 1
        };
        db.Patients.Add(patient);
        db.SaveChanges();                       // деректер қорына сақтау

        Console.WriteLine();
        Console.WriteLine($"Пациент деректер қорына сақталды! Id = {patient.Id}");
        Console.WriteLine($"  {patient.FullName}, {patient.Age} жас, {patient.Gender}");
        Console.WriteLine($"  {patient.Diagnosis} — {patient.Department}, {doctor.FullName}");
        Console.WriteLine($"  Қабылдау: {patient.VisitDate:dd.MM.yyyy} ({WeekDay(patient.VisitDate)}), {patient.VisitDate:HH:mm}" +
                          (patient.IsHospitalized ? ", стационар" : ", амбулатория"));
        Console.WriteLine($"  {doctor.FullName} жүктемесі енді: " +
                          $"{db.Patients.Count(p => p.DoctorId == doctor.Id)} пациент");
    }

    // 9. Пациенттер кестесі — Include (Join), OrderBy()
    static void ShowAllPatients(ClinicContext db)
    {
        // Query Syntax
        var query =
            from p in db.Patients.Include(p => p.Doctor)
            orderby p.Id
            select p;

        var list = query.ToList();
        Console.WriteLine($"--- 9. Пациенттер кестесі (Patients) — {list.Count} жазба ---");
        Console.WriteLine($"  {"Id",3} {"Аты-жөні",-18} {"Жасы",4} {"Жынысы",-6} {"Диагнозы",-18} {"Дәрігер",-18} {"Күні мен уақыты",-16}");
        foreach (var p in list)
            Console.WriteLine($"  {p.Id,3} {p.FullName,-18} {p.Age,4} {p.Gender,-6} {p.Diagnosis,-18} " +
                              $"{p.Doctor.FullName,-18} {p.VisitDate:dd.MM.yyyy HH:mm}" +
                              (p.IsHospitalized ? "  стационар" : ""));
    }

    // 10. Жаңа дәрігер тіркеу
    static void RegisterDoctor(ClinicContext db)
    {
        Console.WriteLine("--- 10. Жаңа дәрігер тіркеу ---");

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

        var doctor = new Doctor { FullName = fullName, Specialization = specialization, Experience = experience };
        db.Doctors.Add(doctor);
        db.SaveChanges();

        Console.WriteLine($"Дәрігер деректер қорына сақталды! Id = {doctor.Id}");
    }

    // 11. Дәрігерлер кестесі — GroupJoin арқылы пациенттер санымен
    static void ShowAllDoctors(ClinicContext db)
    {
        // Query Syntax: GroupJoin (join ... into)
        var query =
            from d in db.Doctors
            join p in db.Patients on d.Id equals p.DoctorId into pg
            orderby d.Id
            select new { d.Id, d.FullName, d.Specialization, d.Experience, Count = pg.Count() };

        var list = query.ToList();
        Console.WriteLine($"--- 11. Дәрігерлер кестесі (Doctors) — {list.Count} жазба ---");
        Console.WriteLine($"  {"Id",3} {"Аты-жөні",-20} {"Мамандығы",-16} {"Өтілі",6} {"Пациент",8}");
        foreach (var d in list)
            Console.WriteLine($"  {d.Id,3} {d.FullName,-20} {d.Specialization,-16} {d.Experience,4} ж {d.Count,8}");
    }

    // 12. Пациентті өшіру
    static void DeletePatient(ClinicContext db)
    {
        Console.WriteLine("--- 12. Пациентті өшіру ---");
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

    static Doctor ChooseDoctor(ClinicContext db)
    {
        var doctors = db.Doctors.OrderBy(d => d.Id).ToList();
        if (doctors.Count == 0) { Console.WriteLine("Дәрігерлер жоқ. Алдымен дәрігер тіркеңіз."); return null; }

        Console.WriteLine("Дәрігерлер:");
        for (int k = 0; k < doctors.Count; k++)
            Console.WriteLine($"  {k + 1}. {doctors[k].FullName} ({doctors[k].Specialization})");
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
