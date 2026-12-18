namespace Practical4Web.Models;

// Диаграмма partial-ына берілетін модель
public class BarsVm
{
    public List<DoctorLoad> Items { get; set; } = new();
    public int Scale { get; set; }          // ең үлкен мән (100%)
    public int? Threshold { get; set; }     // 3-тапсырмадағы шек сызығы
}
