using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Practical4Web.Data;
using Practical4Web.Models;

namespace Practical4Web.Pages;

// Пациенттерді тіркеу беті
public class PatientsModel : PageModel
{
    public List<Patient> Patients { get; private set; } = new();
    public List<string> Doctors { get; private set; } = new();

    [BindProperty, Required(ErrorMessage = "Аты-жөнін жазыңыз"), StringLength(60)]
    public string FullName { get; set; } = "";
    [BindProperty, Range(0, 120, ErrorMessage = "Жасы 0–120 аралығында")]
    public int Age { get; set; } = 30;
    [BindProperty] public string Gender { get; set; } = "Ер";
    [BindProperty, Required(ErrorMessage = "Диагнозды жазыңыз"), StringLength(60)]
    public string Diagnosis { get; set; } = "";
    [BindProperty, Required(ErrorMessage = "Бөлімшені жазыңыз"), StringLength(60)]
    public string Department { get; set; } = "";
    [BindProperty, Required(ErrorMessage = "Дәрігерді таңдаңыз"), StringLength(60)]
    public string Doctor { get; set; } = "";
    [BindProperty] public DateTime VisitDate { get; set; } = new DateTime(2026, 12, 6);
    [BindProperty] public bool IsHospitalized { get; set; }

    public string? Message { get; private set; }

    private void Load()
    {
        lock (PatientData.Sync)
            Patients = PatientData.Patients.OrderBy(p => p.Id).ToList();   // LINQ OrderBy
        Doctors = PatientData.Doctors();
    }

    public void OnGet() => Load();

    public IActionResult OnPostAdd()
    {
        if (!ModelState.IsValid) { Load(); return Page(); }
        var doctor = Doctor.Trim();
        if (!doctor.EndsWith("дәрігер")) doctor += " дәрігер";
        PatientData.Add(new Patient
        {
            FullName = FullName.Trim(), Age = Age, Gender = Gender == "Әйел" ? "Әйел" : "Ер",
            Diagnosis = Diagnosis.Trim(), Department = Department.Trim(), Doctor = doctor,
            VisitDate = VisitDate, IsHospitalized = IsHospitalized
        });
        TempData["msg"] = $"«{FullName.Trim()}» тіркелді → {doctor}. Енді тапсырмаларды қайта орындап көріңіз.";
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        PatientData.Remove(id);
        TempData["msg"] = $"#{id} пациент өшірілді.";
        return RedirectToPage();
    }

    public IActionResult OnPostReset()
    {
        PatientData.Reset();
        TempData["msg"] = "Бастапқы 5 пациент қалпына келтірілді.";
        return RedirectToPage();
    }
}
