// Практикалық жұмыс №15
// 4-практикалық жұмыс. Дәрігерлердің жұмыс жүктемесін есептеу
// Мақсаты: Емхана дәрігерлерінің қабылдаған пациенттер санын анықтау.
// LINQ операторлары: GroupBy(), Count(), Max(), OrderByDescending()
// Әр сұраныс Query Syntax және Method Syntax тәсілдерімен жазылған.

using System.Text;

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string Diagnosis { get; set; }
    public string Department { get; set; }
    public DateTime VisitDate { get; set; }
    public string Doctor { get; set; }
    public bool IsHospitalized { get; set; }
}

public class Program
{
    // Бастапқы деректер жиыны
    static List<Patient> patients = new List<Patient>
    {
        new Patient { Id=1, FullName="Алиев Нұрлан", Age=45, Gender="Ер", Diagnosis="Қант диабеті",
            Department="Эндокринология", VisitDate=new DateTime(2026,12,1),
            Doctor="Серік дәрігер", IsHospitalized=true },

        new Patient { Id=2, FullName="Сейітова Айгүл", Age=32, Gender="Әйел", Diagnosis="Гипертония",
            Department="Кардиология", VisitDate=new DateTime(2026,12,2),
            Doctor="Қасымова дәрігер", IsHospitalized=false },

        new Patient { Id=3, FullName="Омаров Данияр", Age=60, Gender="Ер", Diagnosis="Жүрек ауруы",
            Department="Кардиология", VisitDate=new DateTime(2026,12,3),
            Doctor="Қасымова дәрігер", IsHospitalized=true },

        new Patient { Id=4, FullName="Мұратова Әлия", Age=25, Gender="Әйел", Diagnosis="Гастрит",
            Department="Гастроэнтерология", VisitDate=new DateTime(2026,12,4),
            Doctor="Ахметов дәрігер", IsHospitalized=false },

        new Patient { Id=5, FullName="Беков Арман", Age=70, Gender="Ер", Diagnosis="Қант диабеті",
            Department="Эндокринология", VisitDate=new DateTime(2026,12,5),
            Doctor="Серік дәрігер", IsHospitalized=true },

        new Patient { Id=6, FullName="Жұмабаева Сәуле", Age=52, Gender="Әйел", Diagnosis="Қалқанша без ауруы",
            Department="Эндокринология", VisitDate=new DateTime(2026,12,6),
            Doctor="Серік дәрігер", IsHospitalized=false },

        new Patient { Id=7, FullName="Тоқтаров Бауыржан", Age=38, Gender="Ер", Diagnosis="Гастрит",
            Department="Гастроэнтерология", VisitDate=new DateTime(2026,12,7),
            Doctor="Ахметов дәрігер", IsHospitalized=false }
    };

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            ShowMenu();
            string choice = Console.ReadLine();
            if (choice == null) return;          // енгізу аяқталса — шығу
            Console.WriteLine();

            switch (choice.Trim())
            {
                case "1": DoctorPatientCount(); break;
                case "2": TopDoctor(); break;
                case "3": DoctorsMoreThanTwo(); break;
                case "4": SortByWorkload(); break;
                case "5": DoctorsMoreThanN(); break;
                case "6": PatientsOfDoctor(); break;
                case "7": WorkloadStatistics(); break;
                case "8": RegisterPatient(); break;
                case "9": ShowAllPatients(); break;
                case "0":
                    Console.WriteLine("Бағдарлама аяқталды. Сау болыңыз!");
                    return;
                default:
                    Console.WriteLine("Қате таңдау! 0–9 аралығындағы санды енгізіңіз.");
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
        Console.WriteLine(" 1. Әр дәрігердің қабылдаған пациенттер саны");
        Console.WriteLine(" 2. Ең көп пациент қабылдаған дәрігер");
        Console.WriteLine(" 3. Пациент саны 2-ден жоғары дәрігерлер");
        Console.WriteLine(" 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау");
        Console.WriteLine(" 5. Пациент саны N-нен жоғары дәрігерлер");
        Console.WriteLine(" 6. Дәрігердің пациенттерін көру");
        Console.WriteLine(" 7. Жұмыс жүктемесі бойынша статистика");
        Console.WriteLine(" 8. Жаңа пациент тіркеу");
        Console.WriteLine(" 9. Барлық пациенттер тізімі");
        Console.WriteLine(" 0. Бағдарламадан шығу");
        Console.WriteLine("---------------------------------------------");
        Console.Write(" Тапсырма нөмірін таңдаңыз: ");
    }

    // 1. Әр дәрігердің қабылдаған пациенттер санын есептеу — GroupBy(), Count()
    static void DoctorPatientCount()
    {
        Console.WriteLine("--- 1. Әр дәрігердің қабылдаған пациенттер саны ---");

        // Query Syntax
        var query =
            from p in patients
            group p by p.Doctor into g
            select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("[Query Syntax]");
        foreach (var d in query)
            Console.WriteLine($"  {d.Doctor,-20} — {d.Count} пациент");

        // Method Syntax
        var method = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new { Doctor = g.Key, Count = g.Count() });

        Console.WriteLine("[Method Syntax]");
        foreach (var d in method)
            Console.WriteLine($"  {d.Doctor,-20} — {d.Count} пациент");
    }

    // 2. Ең көп пациент қабылдаған дәрігер — Max(), OrderByDescending()
    static void TopDoctor()
    {
        Console.WriteLine("--- 2. Ең көп пациент қабылдаған дәрігер ---");

        var load = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .ToList();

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
        var top = load.OrderByDescending(d => d.Count).FirstOrDefault();
        Console.WriteLine($"[Method Syntax] {top?.Doctor} — {top?.Count} пациент");
    }

    // 3. Пациент саны 2-ден жоғары дәрігерлер — GroupBy(), Where(), Count()
    static void DoctorsMoreThanTwo()
    {
        Console.WriteLine("--- 3. Пациент саны 2-ден жоғары дәрігерлер ---");
        PrintDoctorsAbove(2);
    }

    // 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау — OrderByDescending()
    static void SortByWorkload()
    {
        Console.WriteLine("--- 4. Жұмыс жүктемесі бойынша сұрыптау (кему ретімен) ---");

        // Query Syntax
        var query =
            from p in patients
            group p by p.Doctor into g
            orderby g.Count() descending, g.Key
            select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("[Query Syntax]");
        int i = 1;
        foreach (var d in query)
            Console.WriteLine($"  {i++}. {d.Doctor,-20} — {d.Count} пациент");

        // Method Syntax
        var method = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.Doctor);

        Console.WriteLine("[Method Syntax]");
        i = 1;
        foreach (var d in method)
            Console.WriteLine($"  {i++}. {d.Doctor,-20} — {d.Count} пациент");
    }

    // 5. Пайдаланушы енгізген N саннан көп пациенті бар дәрігерлер
    static void DoctorsMoreThanN()
    {
        Console.Write("N санын енгізіңіз: ");
        string input = Console.ReadLine();
        if (!int.TryParse(input, out int n) || n < 0)
        {
            Console.WriteLine("Қате! Теріс емес бүтін сан енгізіңіз.");
            return;
        }
        Console.WriteLine($"--- 5. Пациент саны {n}-ден жоғары дәрігерлер ---");
        PrintDoctorsAbove(n);
    }

    static void PrintDoctorsAbove(int n)
    {
        // Query Syntax
        var query =
            from p in patients
            group p by p.Doctor into g
            where g.Count() > n
            select new { Doctor = g.Key, Count = g.Count() };

        // Method Syntax
        var method = patients
            .GroupBy(p => p.Doctor)
            .Where(g => g.Count() > n)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .ToList();

        Console.WriteLine($"[Query Syntax]  табылды: {query.Count()}");
        Console.WriteLine($"[Method Syntax] табылды: {method.Count}");

        if (method.Any())
            foreach (var d in method)
                Console.WriteLine($"  {d.Doctor} — {d.Count} пациент");
        else
            Console.WriteLine($"  Пациент саны {n}-ден жоғары дәрігер жоқ " +
                              $"(ең көбі — {patients.GroupBy(p => p.Doctor).Max(g => g.Count())} пациент).");
    }

    // 6. Таңдалған дәрігердің пациенттері
    static void PatientsOfDoctor()
    {
        var doctors = patients.Select(p => p.Doctor).Distinct().ToList();
        Console.WriteLine("Дәрігерлер:");
        for (int k = 0; k < doctors.Count; k++)
            Console.WriteLine($"  {k + 1}. {doctors[k]}");
        Console.Write("Дәрігер нөмірін немесе тегін енгізіңіз: ");
        string input = (Console.ReadLine() ?? "").Trim();

        string doctor = int.TryParse(input, out int idx) && idx >= 1 && idx <= doctors.Count
            ? doctors[idx - 1]
            : doctors.FirstOrDefault(d => input.Length > 0 &&
                                          d.StartsWith(input, StringComparison.OrdinalIgnoreCase));
        if (doctor == null)
        {
            Console.WriteLine("Мұндай дәрігер табылмады.");
            return;
        }

        // Query Syntax
        var query =
            from p in patients
            where p.Doctor == doctor
            orderby p.VisitDate
            select p;

        Console.WriteLine($"--- 6. {doctor}: {query.Count()} пациент ---");
        foreach (var p in query)
            Console.WriteLine($"  {p.FullName,-16} {p.Age,3} жас  {p.Diagnosis,-13} {p.VisitDate:dd.MM.yyyy}" +
                              (p.IsHospitalized ? "  (стационар)" : ""));
    }

    // 7. Жұмыс жүктемесі бойынша статистика
    static void WorkloadStatistics()
    {
        Console.WriteLine("--- 7. Жұмыс жүктемесі бойынша статистика ---");

        var load = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new
            {
                Doctor = g.Key,
                Count = g.Count(),
                Hospitalized = g.Count(p => p.IsHospitalized)
            })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.Doctor)
            .ToList();

        int total = patients.Count();
        Console.WriteLine($"  Барлық пациент:          {total}");
        Console.WriteLine($"  Дәрігерлер саны:         {load.Count}");
        Console.WriteLine($"  Орташа жүктеме:          {load.Average(d => d.Count):F1} пациент");
        Console.WriteLine($"  Ең үлкен жүктеме (Max):  {load.Max(d => d.Count)}");
        Console.WriteLine($"  Ең аз жүктеме (Min):     {load.Min(d => d.Count)}");
        Console.WriteLine();
        Console.WriteLine($"  {"Дәрігер",-20} {"Пациент",7} {"Үлесі",6} {"Стационар",10}");
        foreach (var d in load)
            Console.WriteLine($"  {d.Doctor,-20} {d.Count,7} {100.0 * d.Count / total,5:F0}% {d.Hospitalized,10}");
    }

    // 8. Жаңа пациент тіркеу
    static void RegisterPatient()
    {
        Console.WriteLine("--- 8. Жаңа пациент тіркеу ---");

        string fullName = ReadText("Аты-жөні: ");
        if (fullName == null) return;

        int age = ReadInt("Жасы (0–120): ", 0, 120);
        if (age < 0) return;

        Console.WriteLine("Жынысы: 1. Ер   2. Әйел");
        int g = ReadInt("Таңдаңыз: ", 1, 2);
        if (g < 0) return;
        string gender = g == 1 ? "Ер" : "Әйел";

        string diagnosis = ReadText("Диагнозы: ");
        if (diagnosis == null) return;

        string department = ChooseOrType("Бөлімше",
            patients.Select(p => p.Department).Distinct().ToList());
        if (department == null) return;

        string doctor = ChooseOrType("Дәрігер",
            patients.Select(p => p.Doctor).Distinct().ToList());
        if (doctor == null) return;

        Console.Write("Қабылдау күні (кк.аа.жжжж, бос қалдырсаңыз — бүгін): ");
        string dateText = (Console.ReadLine() ?? "").Trim();
        DateTime visitDate = DateTime.Today;
        if (dateText.Length > 0 &&
            !DateTime.TryParseExact(dateText, "dd.MM.yyyy", null,
                System.Globalization.DateTimeStyles.None, out visitDate))
        {
            Console.WriteLine("Күн форматы қате! Тіркеу тоқтатылды.");
            return;
        }

        Console.WriteLine("Ауруханаға жатқызылды ма? 1. Иә   2. Жоқ");
        int h = ReadInt("Таңдаңыз: ", 1, 2);
        if (h < 0) return;

        // Жаңа Id — бар Id-лердің ең үлкенінен кейінгі сан (Max())
        int newId = patients.Any() ? patients.Max(p => p.Id) + 1 : 1;

        // Бұрын тіркелген бе — Any()
        bool exists = patients.Any(p =>
            p.FullName.Equals(fullName, StringComparison.OrdinalIgnoreCase) &&
            p.VisitDate == visitDate);
        if (exists)
        {
            Console.WriteLine("Бұл пациент осы күнге бұрын тіркелген!");
            return;
        }

        var patient = new Patient
        {
            Id = newId, FullName = fullName, Age = age, Gender = gender,
            Diagnosis = diagnosis, Department = department, VisitDate = visitDate,
            Doctor = doctor, IsHospitalized = h == 1
        };
        patients.Add(patient);

        Console.WriteLine();
        Console.WriteLine($"Пациент тіркелді! Id = {patient.Id}");
        Console.WriteLine($"  {patient.FullName}, {patient.Age} жас, {patient.Gender}");
        Console.WriteLine($"  {patient.Diagnosis} — {patient.Department}, {patient.Doctor}");
        Console.WriteLine($"  Қабылдау күні: {patient.VisitDate:dd.MM.yyyy}" +
                          (patient.IsHospitalized ? ", стационар" : ", амбулатория"));
        int load = patients.Count(p => p.Doctor == doctor);
        Console.WriteLine($"  {doctor} жүктемесі енді: {load} пациент");
    }

    // 9. Барлық пациенттер тізімі — OrderBy()
    static void ShowAllPatients()
    {
        Console.WriteLine($"--- 9. Барлық пациенттер ({patients.Count}) ---");

        // Query Syntax
        var query =
            from p in patients
            orderby p.Id
            select p;

        foreach (var p in query)
            Console.WriteLine($"  {p.Id,2}. {p.FullName,-16} {p.Age,3} жас  {p.Gender,-4} " +
                              $"{p.Diagnosis,-13} {p.Doctor,-18} {p.VisitDate:dd.MM.yyyy}" +
                              (p.IsHospitalized ? "  (стационар)" : ""));
    }

    // --- Енгізу үшін көмекші әдістер ---

    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = (Console.ReadLine() ?? "").Trim();
        if (text.Length == 0)
        {
            Console.WriteLine("Бос болмауы керек! Тіркеу тоқтатылды.");
            return null;
        }
        return text;
    }

    static int ReadInt(string prompt, int min, int max)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int n) && n >= min && n <= max)
            return n;
        Console.WriteLine($"Қате! {min}–{max} аралығындағы сан енгізіңіз. Тіркеу тоқтатылды.");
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
            Console.WriteLine("Бос болмауы керек! Тіркеу тоқтатылды.");
            return null;
        }
        return input;
    }
}
