// int is a value type, so it stores the value directly and cannot be null.
int age = 30;

// int? is a nullable value type, so it can hold a number or null.
int? optionalAge = null;

// string is a reference type. With nullable reference types enabled, plain string
// is meant to hold real text, not null.
string name = "Sofia";

// string? is a nullable reference type, so it is allowed to be null.
string? nickname = null;

Console.WriteLine($"int: {age} (cannot hold null)");
Console.WriteLine($"int?: {DisplayInt(optionalAge)} (can hold null)");
Console.WriteLine($"string: {name} (should contain text)");
Console.WriteLine($"string?: {DisplayText(nickname)} (can hold null)");

static string DisplayInt(int? value)
{
    return value?.ToString() ?? "null";
}

static string DisplayText(string? value)
{
    return value ?? "null";
}
