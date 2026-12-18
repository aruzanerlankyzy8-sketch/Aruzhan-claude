// Практикалық жұмыс №15
// 4-практикалық жұмыс. Дәрігерлердің жұмыс жүктемесін есептеу
// Мақсаты: Емхана дәрігерлерінің қабылдаған пациенттер санын анықтау.
// LINQ операторлары: GroupBy(), Count(), Max(), OrderByDescending()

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
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Бастапқы деректер жиыны
        List<Patient> patients = new List<Patient>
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
                Doctor="Серік дәрігер", IsHospitalized=true }
        };

        Console.WriteLine("=== 4-практикалық жұмыс. Дәрігерлердің жұмыс жүктемесін есептеу ===\n");

        // ---------------------------------------------------------------
        // 1. Әр дәрігердің қабылдаған пациенттер санын есептеңіз
        // ---------------------------------------------------------------
        Console.WriteLine("1. Әр дәрігердің қабылдаған пациенттер саны");

        // Query Syntax
        var doctorLoadQuery =
            from p in patients
            group p by p.Doctor into g
            select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("   [Query Syntax]");
        foreach (var d in doctorLoadQuery)
            Console.WriteLine($"   {d.Doctor,-20} — {d.Count} пациент");

        // Method Syntax
        var doctorLoad = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new
            {
                Doctor = g.Key,
                Count = g.Count(),
                Patients = g.Select(p => p.FullName).ToList()
            })
            .ToList();

        Console.WriteLine("   [Method Syntax]");
        foreach (var d in doctorLoad)
            Console.WriteLine($"   {d.Doctor,-20} — {d.Count} пациент ({string.Join(", ", d.Patients)})");
        Console.WriteLine();

        // ---------------------------------------------------------------
        // 2. Ең көп пациент қабылдаған дәрігерді табыңыз
        // ---------------------------------------------------------------
        Console.WriteLine("2. Ең көп пациент қабылдаған дәрігер(лер)");

        // Max() арқылы ең үлкен жүктемені табамыз
        int maxCount = doctorLoad.Max(d => d.Count);

        // Query Syntax
        var topDoctorsQuery =
            from d in doctorLoad
            where d.Count == maxCount
            select d.Doctor;

        Console.WriteLine($"   [Query Syntax]  Максималды жүктеме: {maxCount} пациент");
        foreach (var name in topDoctorsQuery)
            Console.WriteLine($"   {name}");

        // Method Syntax
        var topDoctor = doctorLoad
            .OrderByDescending(d => d.Count)
            .FirstOrDefault();

        Console.WriteLine($"   [Method Syntax] Бірінші орындағы дәрігер: {topDoctor?.Doctor} ({topDoctor?.Count} пациент)");
        Console.WriteLine();

        // ---------------------------------------------------------------
        // 3. Пациент саны 2-ден жоғары дәрігерлерді шығарыңыз
        // ---------------------------------------------------------------
        Console.WriteLine("3. Пациент саны 2-ден жоғары (> 2) дәрігерлер");

        // Query Syntax
        var busyDoctorsQuery =
            from p in patients
            group p by p.Doctor into g
            where g.Count() > 2
            select new { Doctor = g.Key, Count = g.Count() };

        // Method Syntax
        var busyDoctors = patients
            .GroupBy(p => p.Doctor)
            .Where(g => g.Count() > 2)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .ToList();

        if (busyDoctors.Any())
        {
            foreach (var d in busyDoctors)
                Console.WriteLine($"   {d.Doctor} — {d.Count} пациент");
        }
        else
        {
            Console.WriteLine($"   [Query Syntax]  табылды: {busyDoctorsQuery.Count()}");
            Console.WriteLine($"   [Method Syntax] табылды: {busyDoctors.Count}");
            Console.WriteLine("   Пациент саны 2-ден жоғары дәрігер жоқ (ең көбі — 2 пациент).");
        }

        // Қосымша: 2 және одан көп пациенті бар дәрігерлер (>= 2)
        var doctors2OrMore = doctorLoad.Where(d => d.Count >= 2);
        Console.WriteLine("   Қосымша — пациент саны 2 және одан көп (>= 2) дәрігерлер:");
        foreach (var d in doctors2OrMore)
            Console.WriteLine($"   {d.Doctor} — {d.Count} пациент");
        Console.WriteLine();

        // ---------------------------------------------------------------
        // 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптаңыз
        // ---------------------------------------------------------------
        Console.WriteLine("4. Дәрігерлер жұмыс жүктемесі бойынша (кему ретімен)");

        // Query Syntax
        var sortedQuery =
            from p in patients
            group p by p.Doctor into g
            orderby g.Count() descending, g.Key
            select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("   [Query Syntax]");
        int rank = 1;
        foreach (var d in sortedQuery)
            Console.WriteLine($"   {rank++}. {d.Doctor,-20} — {d.Count} пациент");

        // Method Syntax
        var sorted = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.Doctor);

        Console.WriteLine("   [Method Syntax]");
        rank = 1;
        int total = patients.Count();
        foreach (var d in sorted)
            Console.WriteLine($"   {rank++}. {d.Doctor,-20} — {d.Count} пациент ({100.0 * d.Count / total:F0}%)");
    }
}
