using System.Diagnostics;
using Practical4Web.Data;
using Practical4Web.Models;
using Practical4Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
// LINQ сервисін деректер жиынымен тіркеу
builder.Services.AddSingleton(new DoctorWorkloadService(PatientData.Patients));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

// ------------------------------------------------------------------
// API: тапсырманы сайтта орындау (▶ Орындау батырмасы осыны шақырады)
// GET /api/task/{n}/{syntax}?min=2   syntax = method | query
// ------------------------------------------------------------------
app.MapGet("/api/task/{n:int}/{syntax}", (int n, string syntax, int? min, DoctorWorkloadService s) =>
{
    bool query = syntax == "query";
    int limit = Math.Clamp(min ?? 2, 0, 50);
    List<DoctorLoad> items;
    string call;
    var sw = Stopwatch.StartNew();

    lock (PatientData.Sync)
    {
        switch (n)
        {
            case 1: items = query ? s.Task1_Query() : s.Task1_Method(); call = query ? "Task1_Query()" : "Task1_Method()"; break;
            case 2: items = query ? s.Task2_Query() : s.Task2_Method(); call = query ? "Task2_Query()" : "Task2_Method()"; break;
            case 3: items = query ? s.Task3_Query(limit) : s.Task3_Method(limit); call = $"{(query ? "Task3_Query" : "Task3_Method")}({limit})"; break;
            case 4: items = query ? s.Task4_Query() : s.Task4_Method(); call = query ? "Task4_Query()" : "Task4_Method()"; break;
            default: return Results.NotFound();
        }
        sw.Stop();

        var all = s.Task4_Method();
        int max = all.Any() ? s.MaxPatientCount() : 0;
        object Map(DoctorLoad d) => new
        {
            doctor = d.Doctor,
            count = d.PatientCount,
            patients = d.Patients,
            color = Ui.Color(d.Doctor),
            initial = Ui.Initial(d.Doctor)
        };

        return Results.Json(new
        {
            task = n,
            syntax = query ? "Query Syntax" : "Method Syntax",
            call = "DoctorWorkloadService." + call,
            engine = "C# LINQ (сервер)",
            elapsedMs = sw.Elapsed.TotalMilliseconds,
            totalPatients = PatientData.Patients.Count(),
            groups = all.Count,
            max,
            min = limit,
            items = items.Select(Map),
            all = all.Select(Map)
        });
    }
});

app.Run();
