namespace Practical15_Task4.Models;

// Пациенттер кестесі (Patients)
public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string Diagnosis { get; set; }
    public string Department { get; set; }
    public DateTime VisitDate { get; set; }
    public bool IsHospitalized { get; set; }

    // Сыртқы кілт (Foreign Key) — пациент қай дәрігерге тіркелген
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; }
}
