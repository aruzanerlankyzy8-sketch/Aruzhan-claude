namespace Practical4Web.Models;

// Тапсырманы сайтта орындау блогының моделі
public class RunnerVm
{
    public int Task { get; set; }
    public string MethodCode { get; set; } = "";
    public string QueryCode { get; set; } = "";
    public string VisualTitle { get; set; } = "";
}
