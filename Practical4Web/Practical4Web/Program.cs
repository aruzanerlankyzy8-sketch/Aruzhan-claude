using Practical4Web.Data;
using Practical4Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
// LINQ сервисін бастапқы деректермен тіркеу
builder.Services.AddSingleton(new DoctorWorkloadService(PatientData.Patients));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
