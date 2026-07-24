namespace FizzBuzz.Tests;

public class FizzBuzzGeneratorTests
{
    [Theory]
    [InlineData(1, "1")]
    [InlineData(2, "2")]
    [InlineData(4, "4")]
    [InlineData(7, "7")]
    public void Generate_ShouldReturnNumber_whereIsNotDivisibleByThreeOrFive(int number, string expected)
    {
        // Arrange
        var fizzBuzzGenerator = new FizzBuzzGenerator();

        // Act
        var result = fizzBuzzGenerator.Generate(number);

        // Assert
        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData(3, "Fizz")]
    [InlineData(6, "Fizz")]
    [InlineData(9, "Fizz")]
    [InlineData(12, "Fizz")]
    public void Generate_ShouldReturnFizz_WhenNumberIsDivisibleByThree(int number, string expected)
    {
        // Arrange
        var fizzBuzzGenerator = new FizzBuzzGenerator();

        // Act
        var result = fizzBuzzGenerator.Generate(number);

        // Assert
        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData(5, "Buzz")]
    [InlineData(10, "Buzz")]
    [InlineData(20, "Buzz")]
    [InlineData(25, "Buzz")]
    public void Generate_ShouldReturnBuzz_WhenNumberIsDivisibleByFive(int number, string expected)
    {
        // Arrange
        var fizzBuzzGenerator = new FizzBuzzGenerator();

        // Act
        var result = fizzBuzzGenerator.Generate(number);

        // Assert
        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData(15)]
    [InlineData(30)]
    [InlineData(45)]
    [InlineData(60)]
    public void Generate_ShouldReturnFizzBuzz_WhenNumberIsDivisibleByThreeAndFive(int number)
    {
        // Arrange
        var fizzBuzzGenerator = new FizzBuzzGenerator();

        // Act
        var result = fizzBuzzGenerator.Generate(number);

        // Assert
        Assert.Equal("FizzBuzz", result);
    }
    
    [Fact]
    public void GenerateRange_ShouldThrowArgumentException_WhenStartIsGreaterThanEnd()
    {
        // Arrange
        var fizzBuzzGenerator = new FizzBuzzGenerator();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => fizzBuzzGenerator.GenerateRange(10, 5));
    }

    [Fact]
    public void GenerateRange_ReturnsExpectedSequence()
    {
        // Arrange
        var generator = new FizzBuzzGenerator();
        
        // Act
        var result = generator.GenerateRange(1, 15);

        var expected = new[]
        {
            "1", "2", "Fizz", "4", "Buzz", "Fizz", "7", "8", "Fizz", "Buzz", "11", "Fizz", "13", "14", "FizzBuzz"
        };

        // Assert
        Assert.Equal(expected, result);
    }
}
