namespace Core;

public interface IPackerUnpacker
{
    List<(Package, int)> Pack(List<(Package, int)> packages);
    List<(Package, int)> UnPack(List<(Package, int)> packages);
}

public class PackerUnpacker : IPackerUnpacker
{
    public List<(Package, int)> Pack(List<(Package, int)> packages)
    {
        throw new NotImplementedException();
    }

    public List<(Package, int)> UnPack(List<(Package, int)> packages)
    {
        var result = new List<(Package package, int count)>();
        foreach (var (package, count) in packages)
        {
            var unpacked = Unpack(package, count);
            foreach (var item in unpacked)
            {
                var index = result.FindIndex(p  => p.package.Name == item.package.Name);
                if (index < 0)
                    result.Add(item);
                else
                    result[index] = (result[index].package, result[index].count + item.count);
            }
        }
        return result;
    }

    private List<(Package package, int count)> Unpack(Package package, int count)
    {
        if (package.Content == null)
            return [(package, count)];
        
        return [
            ..Unpack(package.Content, count * package.Size), 
            ..Unpack(package.Container!, count)
        ];
    }
}