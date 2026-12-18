namespace Practical15_Task4.Models;

// Дәрігерлер кестесі (Doctors)
public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Specialization { get; set; }
    public int Experience { get; set; }          // жұмыс өтілі, жыл
    public int MaxPatientsPerDay { get; set; }   // бір күнде қабылдай алатын пациент саны (лимит)

    // Бір дәрігерде бірнеше пациент болады (1 : көп)
    public List<Patient> Patients { get; set; } = new();
}
