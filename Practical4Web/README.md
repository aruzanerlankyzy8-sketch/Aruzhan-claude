# 4-практикалық жұмыс — сайт (ASP.NET Core Razor Pages, .NET 8)

## Visual Studio-да ашу
1. `Practical4Web.sln` файлын екі рет басыңыз (Visual Studio 2022).
2. Жоғарыдағы жасыл ▶ **http** батырмасын немесе **F5** басыңыз.
3. Браузерде сайт өзі ашылады: http://localhost:5191

Командалық жолмен: `cd Practical4Web` → `dotnet run`

## Құрылымы
- `Models/Patient.cs` — Patient және DoctorLoad кластары
- `Data/PatientData.cs` — бастапқы деректер жиыны (5 пациент)
- `Services/DoctorWorkloadService.cs` — LINQ сұраныстары (Method және Query Syntax)
- `Pages/Task1..Task4.cshtml` — әр тапсырманың беті (код + нәтиже)
- `Pages/Requirements.cshtml` — жалпы талаптар және қорытынды
