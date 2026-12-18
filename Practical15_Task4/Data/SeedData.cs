using Practical15_Task4.Models;

namespace Practical15_Task4.Data;

// Деректер қоры алғаш құрылғанда бастапқы мәліметтерді толтыру
public static class SeedData
{
    public static void Initialize(ClinicContext db)
    {
        db.Database.EnsureCreated();          // clinic.db жоқ болса — құрады

        if (db.Doctors.Any()) return;         // мәліметтер бұрыннан бар

        var serik    = new Doctor { FullName = "Серік дәрігер",    Specialization = "Эндокринолог",    Experience = 12 };
        var kasymova = new Doctor { FullName = "Қасымова дәрігер", Specialization = "Кардиолог",       Experience = 15 };
        var akhmetov = new Doctor { FullName = "Ахметов дәрігер",  Specialization = "Гастроэнтеролог", Experience = 8 };
        db.Doctors.AddRange(serik, kasymova, akhmetov);

        db.Patients.AddRange(
            new Patient { FullName="Алиев Нұрлан", Age=45, Gender="Ер", Diagnosis="Қант диабеті",
                Department="Эндокринология", VisitDate=new DateTime(2026,12,1,9,30,0), Doctor=serik, IsHospitalized=true },
            new Patient { FullName="Сейітова Айгүл", Age=32, Gender="Әйел", Diagnosis="Гипертония",
                Department="Кардиология", VisitDate=new DateTime(2026,12,2,10,15,0), Doctor=kasymova, IsHospitalized=false },
            new Patient { FullName="Омаров Данияр", Age=60, Gender="Ер", Diagnosis="Жүрек ауруы",
                Department="Кардиология", VisitDate=new DateTime(2026,12,3,14,0,0), Doctor=kasymova, IsHospitalized=true },
            new Patient { FullName="Мұратова Әлия", Age=25, Gender="Әйел", Diagnosis="Гастрит",
                Department="Гастроэнтерология", VisitDate=new DateTime(2026,12,4,11,45,0), Doctor=akhmetov, IsHospitalized=false },
            new Patient { FullName="Беков Арман", Age=70, Gender="Ер", Diagnosis="Қант диабеті",
                Department="Эндокринология", VisitDate=new DateTime(2026,12,5,9,0,0), Doctor=serik, IsHospitalized=true },
            new Patient { FullName="Жұмабаева Сәуле", Age=52, Gender="Әйел", Diagnosis="Қалқанша без ауруы",
                Department="Эндокринология", VisitDate=new DateTime(2026,12,6,15,20,0), Doctor=serik, IsHospitalized=false },
            new Patient { FullName="Тоқтаров Бауыржан", Age=38, Gender="Ер", Diagnosis="Гастрит",
                Department="Гастроэнтерология", VisitDate=new DateTime(2026,12,7,16,10,0), Doctor=akhmetov, IsHospitalized=false }
        );

        db.SaveChanges();
    }
}
