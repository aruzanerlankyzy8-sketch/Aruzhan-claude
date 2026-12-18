using Practical4Web.Models;

namespace Practical4Web.Data;

// Бастапқы деректер жиыны және пациенттерді тіркеу.
// Медициналық деректер оқу мақсатында ойдан алынған.
public static class PatientData
{
    public static readonly object Sync = new();

    public static List<Patient> Patients { get; } = Seed();

    public static List<Patient> Seed() => new List<Patient>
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

    // Жаңа пациентті тіркеу. Id = ең үлкен Id + 1 (LINQ Max)
    public static void Add(Patient p)
    {
        lock (Sync)
        {
            p.Id = Patients.Any() ? Patients.Max(x => x.Id) + 1 : 1;
            Patients.Add(p);
        }
    }

    public static void Remove(int id)
    {
        lock (Sync) Patients.RemoveAll(p => p.Id == id);
    }

    public static void Reset()
    {
        lock (Sync)
        {
            Patients.Clear();
            Patients.AddRange(Seed());
        }
    }

    // Тізімде бар дәрігерлер (LINQ Select + Distinct + OrderBy)
    public static List<string> Doctors()
    {
        lock (Sync) return Patients.Select(p => p.Doctor).Distinct().OrderBy(d => d).ToList();
    }
}
