using Microsoft.AspNetCore.Mvc.RazorPages;
using Practical4Web.Data;
using Practical4Web.Models;
using Practical4Web.Services;

namespace Practical4Web.Pages;

public class IndexModel : PageModel
{
    private readonly DoctorWorkloadService _service;
    public IndexModel(DoctorWorkloadService service) => _service = service;

    public List<DoctorLoad> Loads { get; private set; } = new();
    public List<DoctorLoad> TopDoctors { get; private set; } = new();
    public int Max { get; private set; }
    public int TotalPatients { get; private set; }
    public int Over2 { get; private set; }

    public void OnGet()
    {
        Loads = _service.Task4_Method();                 // GroupBy + Count + OrderByDescending
        Max = _service.MaxPatientCount();                // Max
        TopDoctors = _service.Task2_Method();
        TotalPatients = PatientData.Patients.Count();    // Count
        if (Max == 0) Max = 1;
        Over2 = _service.Task3_Method(2).Count;
    }
}
