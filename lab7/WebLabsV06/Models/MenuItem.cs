namespace WebLabsV06.Models;

public class MenuItem
{
    public bool IsPage { get; set; } = false;   // Razor Page или метод контроллера
    public string Area { get; set; } = "";
    public string Action { get; set; } = "";
    public string Controller { get; set; } = "";
    public string Page { get; set; } = "";
    public string Active { get; set; } = "";    // класс CSS активного пункта
    public string Text { get; set; } = "";
}
