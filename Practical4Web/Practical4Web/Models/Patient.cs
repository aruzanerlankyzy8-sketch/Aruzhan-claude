namespace Practical4Web.Models;

// Пациент класы (практикалық жұмыстың деректер қоры)
public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public int Age { get; set; }
    public string Gender { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string Department { get; set; } = "";
    public DateTime VisitDate { get; set; }
    public string Doctor { get; set; } = "";
    public bool IsHospitalized { get; set; }
}

// Дәрігердің жұмыс жүктемесі (LINQ сұранысының нәтижесі)
public class DoctorLoad
{
    public string Doctor { get; set; } = "";
    public int PatientCount { get; set; }
    public List<string> Patients { get; set; } = new();
}
