#nullable enable

// Nullable reference types are enabled, so string? means this variable may be null.
string? name = null;
Console.WriteLine($"Name when it is null: {DisplayText(name)}");

name = "Elena";
Console.WriteLine($"Name after assigning text: {DisplayText(name)}");

static string DisplayText(string? value)
{
    return value ?? "null";
}
