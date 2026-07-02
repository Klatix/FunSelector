namespace FunSelector.Data;

public class Wheel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<WheelItem> Items { get; set; } = [];
}
