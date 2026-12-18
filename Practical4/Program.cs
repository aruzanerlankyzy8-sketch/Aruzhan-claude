// 4-практикалық жұмыс. Дәрігерлердің жұмыс жүктемесін есептеу
// Мақсаты: Емхана дәрігерлерінің қабылдаған пациенттер санын анықтау.
// LINQ операторлары: GroupBy(), Count(), Max(), OrderByDescending()
// Әр тапсырма Method Syntax және Query Syntax тәсілдерімен орындалған.
// Нәтижелер консольге шығарылады.

using System;
using System.Collections.Generic;
using System.Linq;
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

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Бастапқы деректер жиыны
        // (Медициналық деректер оқу мақсатында ойдан алынған)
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
        // 1. Әр дәрігердің қабылдаған пациенттер санын есептеу
        // ---------------------------------------------------------------
        Console.WriteLine("1. Әр дәрігердің қабылдаған пациенттер саны:");

        // Method Syntax
        var doctorLoad = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .ToList();

        Console.WriteLine("   (Method Syntax)");
        foreach (var d in doctorLoad)
            Console.WriteLine($"   {d.Doctor,-20} — {d.Count} пациент");

        // Query Syntax
        var doctorLoadQuery = from p in patients
                              group p by p.Doctor into g
                              select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("   (Query Syntax)");
        foreach (var d in doctorLoadQuery)
            Console.WriteLine($"   {d.Doctor,-20} — {d.Count} пациент");

        // ---------------------------------------------------------------
        // 2. Ең көп пациент қабылдаған дәрігерді табу
        // ---------------------------------------------------------------
        Console.WriteLine("\n2. Ең көп пациент қабылдаған дәрігер(лер):");

        int maxCount = doctorLoad.Max(d => d.Count);          // Max()

        // Method Syntax
        var topDoctors = doctorLoad.Where(d => d.Count == maxCount);
        Console.WriteLine("   (Method Syntax)");
        foreach (var d in topDoctors)
            Console.WriteLine($"   {d.Doctor} — {d.Count} пациент");

        // Query Syntax
        var topDoctorsQuery = from d in doctorLoad
                              where d.Count == doctorLoad.Max(x => x.Count)
                              select d;
        Console.WriteLine("   (Query Syntax)");
        foreach (var d in topDoctorsQuery)
            Console.WriteLine($"   {d.Doctor} — {d.Count} пациент");

        // ---------------------------------------------------------------
        // 3. Пациент саны 2-ден жоғары дәрігерлерді шығару
        // ---------------------------------------------------------------
        Console.WriteLine("\n3. Пациент саны 2-ден жоғары (> 2) дәрігерлер:");

        // Method Syntax
        var busyDoctors = patients
            .GroupBy(p => p.Doctor)
            .Where(g => g.Count() > 2)
            .Select(g => new { Doctor = g.Key, Count = g.Count() })
            .ToList();

        // Query Syntax
        var busyDoctorsQuery = (from p in patients
                                group p by p.Doctor into g
                                where g.Count() > 2
                                select new { Doctor = g.Key, Count = g.Count() }).ToList();

        Console.WriteLine("   (Method Syntax)");
        if (busyDoctors.Any())
            foreach (var d in busyDoctors)
                Console.WriteLine($"   {d.Doctor} — {d.Count} пациент");
        else
            Console.WriteLine("   Мұндай дәрігер жоқ (ең көбі — 2 пациент).");

        Console.WriteLine("   (Query Syntax)");
        if (busyDoctorsQuery.Any())
            foreach (var d in busyDoctorsQuery)
                Console.WriteLine($"   {d.Doctor} — {d.Count} пациент");
        else
            Console.WriteLine("   Мұндай дәрігер жоқ (ең көбі — 2 пациент).");

        // Қосымша: 2 және одан көп (>= 2) пациенті бар дәрігерлер
        Console.WriteLine("   Қосымша — 2 және одан көп (>= 2) пациенті бар дәрігерлер:");
        foreach (var d in doctorLoad.Where(d => d.Count >= 2))
            Console.WriteLine($"   {d.Doctor} — {d.Count} пациент");

        // ---------------------------------------------------------------
        // 4. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау
        // ---------------------------------------------------------------
        Console.WriteLine("\n4. Дәрігерлер жұмыс жүктемесі бойынша (кему ретімен):");

        // Method Syntax
        var sortedDoctors = patients
            .GroupBy(p => p.Doctor)
            .Select(g => new
            {
                Doctor = g.Key,
                Count = g.Count(),
                Patients = string.Join(", ", g.Select(p => p.FullName))
            })
            .OrderByDescending(d => d.Count)
            .ThenBy(d => d.Doctor);

        Console.WriteLine("   (Method Syntax)");
        int rank = 1;
        foreach (var d in sortedDoctors)
            Console.WriteLine($"   {rank++}. {d.Doctor,-20} — {d.Count} пациент ({d.Patients})");

        // Query Syntax
        var sortedDoctorsQuery = from p in patients
                                 group p by p.Doctor into g
                                 orderby g.Count() descending, g.Key
                                 select new { Doctor = g.Key, Count = g.Count() };

        Console.WriteLine("   (Query Syntax)");
        rank = 1;
        foreach (var d in sortedDoctorsQuery)
            Console.WriteLine($"   {rank++}. {d.Doctor,-20} — {d.Count} пациент");

        Console.WriteLine("\nБағдарлама аяқталды. Шығу үшін Enter басыңыз...");
        if (!Console.IsInputRedirected) Console.ReadLine();
    }
}
