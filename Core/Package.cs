namespace Core;

public class Package
{
    public string Name { get; set; }
    public Package? Content { get; private set; }
    public Package? Container { get; private set; }
    public int Size { get; private set; }
    public bool CanContain { get; private set; }
    public bool CanBeContained { get; private set; }
    public bool IsComposite => Content != null;
    public bool HasContainer => Container != null;

    public Package(
        string name, 
        int size, 
        bool canContain, 
        bool canBeContained, 
        Package? container = null, 
        Package? content = null)
    {
        Container = container;
        Content = content;
        Name = name;
        Size = size;
        CanContain = canContain;
        CanBeContained = canBeContained;
        
        if (content?.CanBeContained == false)
            throw new Exception("Content package cannot be contained.");
        
        if (Container?.CanContain == false)
            throw new Exception("Container package cannot contain other packages.");
        
        if (Container?.Content != null)
            throw new Exception("Container should be a base package.");
        
        if (container != null && content == null)
            throw new Exception("Content should be defined");
        
        if (size <=0)
            throw new Exception("Package size must be greater than zero.");
    }
}
