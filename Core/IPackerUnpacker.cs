namespace Core;

public interface IPackerUnpacker
{
    List<(Package package, int count)> Pack(List<(Package package, int count)> packages, List<Package> catalog);
    List<(Package package, int count)> Unpack(List<(Package package, int count)> packages);
}

public class PackerUnpacker : IPackerUnpacker
{
    public List<(Package package, int count)> Pack(List<(Package package, int count)> packages, List<Package> catalog)
    {
        var unpacked = Unpack(packages);
        
        var ordered = catalog
            .OrderBy(Depth)
            .ThenBy(x => x.Size)
            .ToList();
        
        foreach (var package in ordered)
        {
             Pack(unpacked, package);
        }

        return unpacked; 
    }

    private static void Pack(List<(Package package, int count)> unpacked, Package package)
    {
        if (package.Content == null)
            return;
        
        Pack(unpacked, package.Content);

        var contentIndex = unpacked.FindIndex(p => p.package.Name == package.Content.Name);
        var availableContentCount = contentIndex >= 0 ? unpacked[contentIndex].count : 0;
        var containerIndex = unpacked.FindIndex(p => p.package.Name == package.Container!.Name);
        var availableContainerCount = containerIndex >= 0 ? unpacked[containerIndex].count : 0;
        
        var packableContentCount = Math.Min(availableContainerCount * package.Size, availableContentCount - availableContentCount % package.Size);
        var packableContainerCount = packableContentCount / package.Size;
        if (contentIndex >= 0)
            unpacked[contentIndex] = (unpacked[contentIndex].package, unpacked[contentIndex].count - packableContentCount);

        if (containerIndex >= 0)
            unpacked[containerIndex] = (unpacked[containerIndex].package, unpacked[containerIndex].count - packableContainerCount);
        
        var packageIndex = unpacked.FindIndex(p => p.package.Name == package.Name);
        if (packageIndex >= 0)
            unpacked[packageIndex] = (unpacked[packageIndex].package, unpacked[packageIndex].count + packableContainerCount);
        else if (packableContainerCount > 0)
        {
            unpacked.Add((package, packableContainerCount));
        }
    }

    private static int Depth(Package package)
    {
        if (package.Content == null)
            return 1;
        return Depth(package.Content) + 1;
    }

    public List<(Package package, int count)> Unpack(List<(Package package, int count)> packages)
    {
        var result = new List<(Package package, int count)>();
        foreach (var (package, count) in packages)
        {
            var unpacked = Unpack(package, count);
            foreach (var item in unpacked)
            {
                var index = result.FindIndex(p => p.package.Name == item.package.Name);
                if (index < 0)
                    result.Add(item);
                else
                    result[index] = (result[index].package, result[index].count + item.count);
            }
        } 
         
        return result;
    }

    private static List<(Package package, int count)> Unpack(Package package, int count)
    {
        if (package.Content == null)
            return [(package, count)];

        return
        [
            ..Unpack(package.Content, count * package.Size),
            ..Unpack(package.Container!, count)
        ];
    }
}