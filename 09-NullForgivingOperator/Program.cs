string? title = GetTitle();

// ! tells the compiler, "I know this is not null here."
// It only suppresses the warning. It does not add a runtime null check.
Console.WriteLine($"Title length: {title!.Length}");

// Warning: use ! carefully. It should not replace proper null checks in normal code.

static string? GetTitle()
{
    // This demo returns a real value, so using ! is safe in this exact case.
    return "Nullable types";
}
