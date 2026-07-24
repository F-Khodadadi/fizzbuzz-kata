using FizzBuzz;

var generator = new FizzBuzzGenerator();

var results = generator.GenerateRange(1, 100);

foreach (var result in results)
{
    Console.WriteLine(result);
}