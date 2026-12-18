using Practical4Web.Models;

namespace Practical4Web.Data;

// Бастапқы деректер жиыны.
// Медициналық деректер оқу мақсатында ойдан алынған.
public static class PatientData
{
    public static List<Patient> Patients { get; } = new List<Patient>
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
}
