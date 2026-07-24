using FizzBuzz;

var rules = new[]
{
    new SubstitutionRule(3, "Bar"),
    new SubstitutionRule(4, "Baz"),
    new SubstitutionRule(2, "Foo")
};

var generator = new RuleBasedGenerator(rules);

var results = generator.GenerateRange(1, 20);

foreach (var result in results)
{
    Console.WriteLine(result);
}