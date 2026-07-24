namespace FizzBuzz;

public class FizzBuzzGenerator
{
    public string Generate(int number)
    {
        var result = string.Empty;

        if (number % 3 == 0)
            result += "Fizz";
        if (number % 5 == 0)
            result += "Buzz";

        return string.IsNullOrEmpty(result) 
            ? number.ToString() 
            : result;
    }

    public IEnumerable<string> GenerateRange(int start, int end)
    {
        if(start>end)
            throw new ArgumentException("Start must be less than or equal to end.");
        return Enumerable.Range(start, end-start+1).Select(Generate);
    }
}