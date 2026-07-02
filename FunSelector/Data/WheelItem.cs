namespace FunSelector.Data;

public class WheelItem
{
    public int Id { get; set; }
    public int WheelId { get; set; }
    public string Name { get; set; } = "";
    public bool IsEnabled { get; set; } = true;
}
