namespace Core.Test;

public class PackerUnpackerUnpackTest
{
    private readonly Package _beer;
    private readonly Package _bottle;
    private readonly Package _crate;
    private readonly Package _bottleOfBeer;
    private readonly Package _crateOfBottles;
    private readonly Package _crateOfBeers;
    
    private readonly Package _wine;
    private readonly Package _fourPackOfWine;      // bundle of a base package
    private readonly Package _sixPackOfBeer;       // bundle of a composite
    private readonly Package _crateOfSixPacks;     // composite whose content is a bundle

    private readonly IPackerUnpacker _unpacker;

    public PackerUnpackerUnpackTest()
    {
        _beer = new Package("beer", 1, false, true);
        _bottle = new Package("bottle", 1, true, true);
        _crate = new Package("crate", 1, true, false);
        _bottleOfBeer = new Package("bottle-of-beer", 1, false, true, _bottle, _beer);
        _crateOfBottles = new Package("crate-of-bottles", 24, false, false, _crate, _bottle);
        _crateOfBeers = new Package("crate-of-beers", 24, false, false, _crate, _bottleOfBeer);
        _unpacker = new PackerUnpacker();
        
        // in the constructor, after the existing packages:
        _wine = new Package("wine", 1, false, true);
        _fourPackOfWine = new Package("four-pack-of-wine", 4, false, false, content: _wine);
        _sixPackOfBeer = new Package("six-pack-of-beer", 6, false, true, content: _bottleOfBeer);
        _crateOfSixPacks = new Package("crate-of-six-packs", 4, false, false, _crate, _sixPackOfBeer);
    }
    
    private static Dictionary<string, int> ByName(List<(Package package, int count)> items) =>
        items.ToDictionary(x => x.package.Name, x => x.count);
    
    [Fact]
    public void WhenBasePackagesOnly_ResultShouldBeTheSame()
    {
        var unpacked = _unpacker.Unpack([(_beer, 1)]);

        var item = Assert.Single(unpacked);
        Assert.Equal("beer", item.package.Name);
        Assert.Equal(1, item.count);
    }
    
    [Fact]
    public void WhenEmptyInput_ResultShouldBeEmpty()
    {
        var unpacked = _unpacker.Unpack([]);

        Assert.Empty(unpacked);
    }
    
    [Fact]
    public void WhenSameBasePackageListedTwice_CountsShouldBeSummed()
    {
        var unpacked = _unpacker.Unpack([(_beer, 2), (_beer, 3)]);

        Assert.Equal(new Dictionary<string, int> { ["beer"] = 5 }, ByName(unpacked));
    }
    
    [Fact]
    public void WhenOneLevelComposite_ShouldReturnContentAndContainer()
    {
        var unpacked = _unpacker.Unpack([(_bottleOfBeer, 3)]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["beer"] = 3,
            ["bottle"] = 3
        }, ByName(unpacked));
    }
    
    [Fact]
    public void WhenCompositeWithSize_ContentShouldBeMultipliedBySizeOnce()
    {
        var unpacked = _unpacker.Unpack([(_crateOfBottles, 2)]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["bottle"] = 48,   // 2 * 24, not 2 * 24 * 24
            ["crate"] = 2
        }, ByName(unpacked));
    }
    
    [Fact]
    public void WhenNestedComposite_ShouldUnpackAllLevels()
    {
        var unpacked = _unpacker.Unpack([(_crateOfBeers, 2)]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["beer"] = 48,
            ["bottle"] = 48,
            ["crate"] = 2
        }, ByName(unpacked));
    }
    
    [Fact]
    public void WhenCompositeAndBasePackageShareAPart_CountsShouldBeMerged()
    {
        var unpacked = _unpacker.Unpack([(_crateOfBottles, 1), (_bottle, 5)]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["bottle"] = 29,
            ["crate"] = 1
        }, ByName(unpacked));
    }
    
    [Fact]
    public void WhenDifferentCompositesShareParts_CountsShouldBeMerged()
    {
        var unpacked = _unpacker.Unpack([(_crateOfBeers, 1), (_crateOfBottles, 1)]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["beer"] = 24,
            ["bottle"] = 48,   // 24 from the beer crate + 24 from the bottle crate
            ["crate"] = 2
        }, ByName(unpacked));
    }
    
    [Fact]
    public void ShouldNotReturnDuplicateNames()
    {
        var unpacked = _unpacker.Unpack([(_crateOfBeers, 1), (_crateOfBottles, 1), (_bottle, 1)]);

        Assert.Equal(unpacked.Count, unpacked.Select(x => x.package.Name).Distinct().Count());
    }
    
    [Fact]
    public void WhenBundle_ShouldReturnContentOnly()
    {
        var unpacked = _unpacker.Unpack([(_fourPackOfWine, 2)]);

        Assert.Equal(new Dictionary<string, int> { ["wine"] = 8 }, ByName(unpacked));
    }

    [Fact]
    public void WhenBundleAndBasePackageShareContent_CountsShouldBeMerged()
    {
        var unpacked = _unpacker.Unpack([(_fourPackOfWine, 1), (_wine, 3)]);

        Assert.Equal(new Dictionary<string, int> { ["wine"] = 7 }, ByName(unpacked));
    }

    [Fact]
    public void WhenBundleOfComposite_ShouldUnpackAllLevels()
    {
        var unpacked = _unpacker.Unpack([(_sixPackOfBeer, 2)]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["beer"] = 12,
            ["bottle"] = 12
        }, ByName(unpacked));
    }

    [Fact]
    public void WhenCompositeContainsBundle_ShouldUnpackAllLevels()
    {
        var unpacked = _unpacker.Unpack([(_crateOfSixPacks, 1)]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["beer"] = 24,
            ["bottle"] = 24,
            ["crate"] = 1
        }, ByName(unpacked));
    }
}