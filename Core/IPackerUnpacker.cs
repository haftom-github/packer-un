namespace Core;

public interface IPackerUnpacker
{
    List<(Package, int)> Pack(List<(Package, int)> packages);
    List<(Package, int)> UnPack(List<(Package, int)> packages);
}