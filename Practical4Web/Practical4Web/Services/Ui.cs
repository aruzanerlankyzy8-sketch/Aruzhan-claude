namespace Practical4Web.Services;

// Интерфейске арналған көмекші әдістер (аватар әрпі мен түсі)
public static class Ui
{
    private static readonly string[] Colors = { "#ff6b5b", "#12b5a6", "#f5a623", "#4c7cf0", "#d6457a", "#7b61ff", "#2e9e4f" };

    public static string Initial(string doctor) =>
        string.IsNullOrWhiteSpace(doctor) ? "?" : doctor.Trim()[0].ToString().ToUpper();

    public static string Color(string doctor)
    {
        // Әр дәрігерге өз түсі: бастапқы деректердегі дәрігерлер реті + жаңа дәрігерлер (LINQ Select, Distinct, Concat)
        var doctors = Practical4Web.Data.PatientData.Seed()
            .Select(p => p.Doctor)
            .Concat(Practical4Web.Data.PatientData.Patients.Select(p => p.Doctor))
            .Distinct()
            .ToList();
        int i = Math.Max(doctors.IndexOf(doctor), 0);
        return Colors[i % Colors.Length];
    }

    public static string Short(string doctor) => doctor.Replace(" дәрігер", "");
}
