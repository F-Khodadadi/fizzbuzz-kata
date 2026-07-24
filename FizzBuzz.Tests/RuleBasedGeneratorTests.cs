namespace FizzBuzz.Tests;

public class RuleBasedGeneratorTests
{
    private static RuleBasedGenerator CreateGenerator()
    {
        var rules = new[]
        {
            new SubstitutionRule(3, "Bar"),
            new SubstitutionRule(4, "Baz"),
            new SubstitutionRule(2, "Foo")
        };

        return new RuleBasedGenerator(rules);
    }
    
    [Fact]
    public void Generate_ReturnsNumber_WhenNoRuleMatches()
    {
        var generator = CreateGenerator();

        var result = generator.Generate(5);

        Assert.Equal("5", result);
    }
    
    [Theory]
    [InlineData(2, "Foo")]
    [InlineData(3, "Bar")]
    [InlineData(4, "FooBaz")]
    [InlineData(6, "FooBar")]
    [InlineData(12, "FooBarBaz")]
    public void Generate_ReturnsWordsForMatchingRules(
        int number,
        string expected)
    {
        var generator = CreateGenerator();

        var result = generator.Generate(number);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Generate_OrdersWordsByAscendingDivisor()
    {
        var rules = new[]
        {
            new SubstitutionRule(4, "Baz"),
            new SubstitutionRule(2, "Foo"),
            new SubstitutionRule(3, "Bar")
        };

        var generator = new RuleBasedGenerator(rules);

        var result = generator.Generate(12);

        Assert.Equal("FooBarBaz", result);
    }

    [Fact]
    public void GenerateRange_ReturnsExpectedSequence()
    {
        var generator = CreateGenerator();

        var result = generator.GenerateRange(1, 6);

        var expected = new[]
        {
            "1",
            "Foo",
            "Bar",
            "FooBaz",
            "5",
            "FooBar"
        };

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Constructor_Throws_WhenRulesAreNull()
    {
        Assert.Throws<ArgumentNullException>(
            () => new RuleBasedGenerator(null!));
    }


}