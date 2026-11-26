namespace Core;

public class Package
{
    public string Name { get; set; } = null!;
    public Package? Content { get; set; }
    public Package? Container { get; set; }
    public int Size { get; set; }
}
