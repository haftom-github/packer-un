namespace Core.Test;

public class PackerUnpackerPackTest
{
    private readonly Package _beer;
    private readonly Package _bottle;
    private readonly Package _crate;
    private readonly Package _bottleOfBeer;
    private readonly Package _crateOfBottles;
    private readonly Package _crateOfBeers;

    private readonly Package _wine;
    private readonly Package _fourPackOfWine; // bundle of a base package
    private readonly Package _sixPackOfBeer; // bundle of a composite
    private readonly Package _crateOfSixPacks; // composite whose content is a bundle

    private readonly IPackerUnpacker _unpacker;

    public PackerUnpackerPackTest()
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
        items.Where(x => x.count > 0).ToDictionary(x => x.package.Name, x => x.count);

    // ---------- Basics ----------
    [Fact]
    public void WhenEmptyInput_ResultShouldBeEmpty()
    {
        var packed = _unpacker.Pack([], [_crateOfBottles]);

        Assert.Empty(packed);
    }

    [Fact]
    public void WhenEmptyCatalog_ResultShouldBeTheUnpackedInput()
    {
        var packed = _unpacker.Pack([(_bottle, 24), (_crate, 1)], []);

        Assert.Equal(new Dictionary<string, int> { ["bottle"] = 24, ["crate"] = 1 }, ByName(packed));
    }

    [Fact]
    public void WhenExactlyEnoughParts_ShouldFormOneComposite()
    {
        var packed = _unpacker.Pack([(_bottle, 24), (_crate, 1)], [_crateOfBottles]);

        Assert.Equal(new Dictionary<string, int> { ["crate-of-bottles"] = 1 }, ByName(packed));
    }

    [Fact]
    public void WhenInputIsAlreadyPacked_ShouldStayPacked()
    {
        var packed = _unpacker.Pack([(_crateOfBottles, 2)], [_crateOfBottles]);

        Assert.Equal(new Dictionary<string, int> { ["crate-of-bottles"] = 2 }, ByName(packed));
    }

    // ---------- Limits and leftovers ----------

    [Fact]
    public void WhenNotEnoughContent_ShouldNotPack()
    {
        var packed = _unpacker.Pack([(_bottle, 23), (_crate, 1)], [_crateOfBottles]);

        Assert.Equal(new Dictionary<string, int> { ["bottle"] = 23, ["crate"] = 1 }, ByName(packed));
    }

    [Fact]
    public void WhenNoContainers_ShouldNotPack()
    {
        var packed = _unpacker.Pack([(_bottle, 48)], [_crateOfBottles]);

        Assert.Equal(new Dictionary<string, int> { ["bottle"] = 48 }, ByName(packed));
    }

    [Fact]
    public void WhenContentHasRemainder_RemainderShouldStayLoose()
    {
        var packed = _unpacker.Pack([(_bottle, 50), (_crate, 2)], [_crateOfBottles]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["crate-of-bottles"] = 2,
            ["bottle"] = 2
        }, ByName(packed));
    }

    [Fact]
    public void WhenLimitedByContainers_ExtraContentShouldStayLoose()
    {
        var packed = _unpacker.Pack([(_bottle, 48), (_crate, 1)], [_crateOfBottles]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["crate-of-bottles"] = 1,
            ["bottle"] = 24
        }, ByName(packed));
    }

    [Fact]
    public void WhenLimitedByContent_ExtraContainersShouldStayLoose()
    {
        var packed = _unpacker.Pack([(_bottle, 30), (_crate, 5)], [_crateOfBottles]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["crate-of-bottles"] = 1,
            ["bottle"] = 6,
            ["crate"] = 4
        }, ByName(packed));
    }

    [Fact]
    public void WhenNothingPackable_ShouldNotReturnZeroCountRows()
    {
        var packed = _unpacker.Pack([(_bottle, 5), (_crate, 1)], [_crateOfBottles]);

        Assert.DoesNotContain(packed, x => x.count <= 0);
        Assert.DoesNotContain(packed, x => x.package.Name == "crate-of-bottles");
    }

    // ---------- Nested composites ----------

    [Fact]
    public void WhenNestedComposite_ShouldPackInnerFirstThenOuter()
    {
        var packed = _unpacker.Pack(
            [(_beer, 24), (_bottle, 24), (_crate, 1)],
            [_bottleOfBeer, _crateOfBeers]);

        Assert.Equal(new Dictionary<string, int> { ["crate-of-beers"] = 1 }, ByName(packed));
    }

    [Fact]
    public void WhenNestedButNoOuterContainer_ShouldOnlyPackInner()
    {
        var packed = _unpacker.Pack(
            [(_beer, 24), (_bottle, 24)],
            [_bottleOfBeer, _crateOfBeers]);

        Assert.Equal(new Dictionary<string, int> { ["bottle-of-beer"] = 24 }, ByName(packed));
    }

    [Fact]
    public void WhenCatalogHasOuterButNotInner_ShouldNotPackAnything()
    {
        var packed = _unpacker.Pack(
            [(_beer, 24), (_bottle, 24), (_crate, 1)],
            [_crateOfBeers]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["crate-of-beers"] = 1
        }, ByName(packed));
    }

    [Fact]
    public void WhenCompositesCompeteForSameParts_LargerSizeWins()
    {
        var packed = _unpacker.Pack(
            [(_beer, 24), (_bottle, 24), (_crate, 1)],
            [_bottleOfBeer, _crateOfBottles]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["bottle-of-beer"] = 24,
            ["crate"] = 1
        }, ByName(packed));
    }

    [Fact]
    public void WhenBundle_ShouldPackWithoutContainer()
    {
        var packed = _unpacker.Pack([(_wine, 10)], [_fourPackOfWine]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["four-pack-of-wine"] = 2,
            ["wine"] = 2
        }, ByName(packed));
    }

    [Fact]
    public void WhenBundleAndExactlyEnoughContent_ShouldLeaveNoRemainder()
    {
        var packed = _unpacker.Pack([(_wine, 8)], [_fourPackOfWine]);

        Assert.Equal(new Dictionary<string, int> { ["four-pack-of-wine"] = 2 }, ByName(packed));
    }

    [Fact]
    public void WhenBundleAndNotEnoughContent_ShouldNotPack()
    {
        var packed = _unpacker.Pack([(_wine, 3)], [_fourPackOfWine]);

        Assert.Equal(new Dictionary<string, int> { ["wine"] = 3 }, ByName(packed));
    }

    [Fact]
    public void WhenBundleAndNoContentInInput_ShouldReturnEmpty()
    {
        var packed = _unpacker.Pack([], [_fourPackOfWine]);

        Assert.Empty(packed);
    }

    [Fact]
    public void WhenBundleAlreadyPacked_ShouldStayPacked()
    {
        var packed = _unpacker.Pack([(_fourPackOfWine, 3)], [_fourPackOfWine]);

        Assert.Equal(new Dictionary<string, int> { ["four-pack-of-wine"] = 3 }, ByName(packed));
    }

    [Fact]
    public void WhenBundleOfComposite_ShouldPackInnerThenBundle()
    {
        var packed = _unpacker.Pack(
            [(_beer, 12), (_bottle, 12)],
            [_bottleOfBeer, _sixPackOfBeer]);

        Assert.Equal(new Dictionary<string, int> { ["six-pack-of-beer"] = 2 }, ByName(packed));
    }

    [Fact]
    public void WhenCompositeContainsBundle_ShouldPackAllLevels()
    {
        var packed = _unpacker.Pack(
            [(_beer, 24), (_bottle, 24), (_crate, 1)],
            [_bottleOfBeer, _sixPackOfBeer, _crateOfSixPacks]);

        Assert.Equal(new Dictionary<string, int> { ["crate-of-six-packs"] = 1 }, ByName(packed));
    }

    [Fact]
    public void WhenBundleAndCompositeAreUnrelated_BothShouldPack()
    {
        var packed = _unpacker.Pack(
            [(_wine, 4), (_bottle, 24), (_crate, 1)],
            [_fourPackOfWine, _crateOfBottles]);

        Assert.Equal(new Dictionary<string, int>
        {
            ["four-pack-of-wine"] = 1,
            ["crate-of-bottles"] = 1
        }, ByName(packed));
    }

    [Fact]
    public void WhenBundleInInput_RoundTripShouldHold()
    {
        List<(Package package, int count)> input = [(_fourPackOfWine, 2), (_wine, 3), (_sixPackOfBeer, 1)];
        List<Package> catalog = [_fourPackOfWine, _bottleOfBeer, _sixPackOfBeer];

        var packed = _unpacker.Pack(input, catalog);

        Assert.Equal(ByName(_unpacker.Unpack(input)), ByName(_unpacker.Unpack(packed)));
    }
}