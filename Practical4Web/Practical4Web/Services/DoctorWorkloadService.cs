using Practical4Web.Models;

namespace Practical4Web.Services;

// 4-практикалық жұмыс. Дәрігерлердің жұмыс жүктемесін есептеу.
// Қолданылатын LINQ операторлары: GroupBy(), Count(), Max(), OrderByDescending().
// Әр тапсырма екі тәсілмен орындалады: Method Syntax және Query Syntax.
public class DoctorWorkloadService
{
    private readonly List<Patient> _patients;

    public DoctorWorkloadService(List<Patient> patients)
    {
        _patients = patients;
    }

    // ---------------------------------------------------------------
    // 1-тапсырма. Әр дәрігердің қабылдаған пациенттер санын есептеу
    // GroupBy() + Count()
    // ---------------------------------------------------------------
    public List<DoctorLoad> Task1_Method()
    {
        return _patients
            .GroupBy(p => p.Doctor)
            .Select(g => new DoctorLoad
            {
                Doctor = g.Key,
                PatientCount = g.Count(),
                Patients = g.Select(p => p.FullName).ToList()
            })
            .ToList();
    }

    public List<DoctorLoad> Task1_Query()
    {
        var result = from p in _patients
                     group p by p.Doctor into g
                     select new DoctorLoad
                     {
                         Doctor = g.Key,
                         PatientCount = g.Count(),
                         Patients = (from x in g select x.FullName).ToList()
                     };
        return result.ToList();
    }

    // ---------------------------------------------------------------
    // 2-тапсырма. Ең көп пациент қабылдаған дәрігерді табу
    // GroupBy() + Count() + Max()
    // ---------------------------------------------------------------
    public int MaxPatientCount()
    {
        if (!_patients.Any()) return 0;
        return _patients
            .GroupBy(p => p.Doctor)
            .Max(g => g.Count());
    }

    public List<DoctorLoad> Task2_Method()
    {
        if (!_patients.Any()) return new List<DoctorLoad>();
        int max = _patients.GroupBy(p => p.Doctor).Max(g => g.Count());

        return _patients
            .GroupBy(p => p.Doctor)
            .Where(g => g.Count() == max)
            .Select(g => new DoctorLoad { Doctor = g.Key, PatientCount = g.Count() })
            .ToList();
    }

    public List<DoctorLoad> Task2_Query()
    {
        var groups = from p in _patients
                     group p by p.Doctor into g
                     select new DoctorLoad { Doctor = g.Key, PatientCount = g.Count() };

        if (!groups.Any()) return new List<DoctorLoad>();
        int max = (from d in groups select d.PatientCount).Max();

        var result = from d in groups
                     where d.PatientCount == max
                     select d;
        return result.ToList();
    }

    // ---------------------------------------------------------------
    // 3-тапсырма. Пациент саны 2-ден жоғары дәрігерлерді шығару
    // GroupBy() + Count() + Where()
    // ---------------------------------------------------------------
    public List<DoctorLoad> Task3_Method(int min)
    {
        return _patients
            .GroupBy(p => p.Doctor)
            .Where(g => g.Count() > min)
            .Select(g => new DoctorLoad { Doctor = g.Key, PatientCount = g.Count() })
            .ToList();
    }

    public List<DoctorLoad> Task3_Query(int min)
    {
        var result = from p in _patients
                     group p by p.Doctor into g
                     where g.Count() > min
                     select new DoctorLoad { Doctor = g.Key, PatientCount = g.Count() };
        return result.ToList();
    }

    // ---------------------------------------------------------------
    // 4-тапсырма. Дәрігерлерді жұмыс жүктемесі бойынша сұрыптау
    // GroupBy() + Count() + OrderByDescending()
    // ---------------------------------------------------------------
    public List<DoctorLoad> Task4_Method()
    {
        return _patients
            .GroupBy(p => p.Doctor)
            .Select(g => new DoctorLoad
            {
                Doctor = g.Key,
                PatientCount = g.Count(),
                Patients = g.Select(p => p.FullName).ToList()
            })
            .OrderByDescending(d => d.PatientCount)
            .ThenBy(d => d.Doctor)
            .ToList();
    }

    public List<DoctorLoad> Task4_Query()
    {
        var result = from p in _patients
                     group p by p.Doctor into g
                     orderby g.Count() descending, g.Key
                     select new DoctorLoad
                     {
                         Doctor = g.Key,
                         PatientCount = g.Count(),
                         Patients = (from x in g select x.FullName).ToList()
                     };
        return result.ToList();
    }
}
