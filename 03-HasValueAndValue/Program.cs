// Always check first because reading Value when null would throw an exception.
int? score = null;

if (score.HasValue)
{
    Console.WriteLine($"Score: {score.Value}");
}
else
{
    Console.WriteLine("No value");
}

score = 88;

if (score.HasValue)
{
    Console.WriteLine($"Score after assignment: {score.Value}");
}
else
{
    Console.WriteLine("No value");
}
