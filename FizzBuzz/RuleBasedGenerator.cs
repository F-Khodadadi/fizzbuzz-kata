namespace FizzBuzz;

public class RuleBasedGenerator
{
    private readonly IReadOnlyList<SubstitutionRule> _rules;

    public RuleBasedGenerator(IReadOnlyList<SubstitutionRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules, nameof(rules));
        _rules = rules
            .OrderBy(r => r.Divisor)
            .ToList();
    }

    public string Generate(int number)
    {
        var matchingWords = _rules.Where(rule => number % rule.Divisor == 0);
        var result = string.Concat(matchingWords.Select(rule => rule.Word));
        return string.IsNullOrEmpty(result) ? number.ToString() : result;
    }
    
    public IEnumerable<string> GenerateRange(int start, int end)
    {
        if (start > end)
            throw new ArgumentException("Start must be less than or equal to end.");
        
        return Enumerable.Range(start, end - start + 1)
            .Select(Generate);
    }
}