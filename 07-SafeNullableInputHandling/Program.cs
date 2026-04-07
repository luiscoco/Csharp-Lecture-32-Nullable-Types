// Nullable types are useful for optional input because the user may leave a field blank.
Console.Write("Enter your age (leave blank if you want): ");
string? input = Console.ReadLine();

int? age = null;

if (string.IsNullOrWhiteSpace(input))
{
    age = null;
}
else if (int.TryParse(input, out int parsedAge))
{
    age = parsedAge;
}
else
{
    Console.WriteLine("That was not a valid whole number, so no age was stored.");
}

if (age.HasValue)
{
    Console.WriteLine($"Age provided: {age.Value}");
}
else
{
    Console.WriteLine("No age was provided.");
}
