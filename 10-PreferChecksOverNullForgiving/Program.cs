// Using ! works only when the programmer is correct about the value not being null.
string? titleWithBang = GetTrustedTitle();
Console.WriteLine($"Using !: {titleWithBang!.ToUpper()}");

// A proper null check is usually safer and clearer because it handles both cases.
string? titleWithCheck = GetOptionalTitle();

if (titleWithCheck is not null)
{
    Console.WriteLine($"Using a null check: {titleWithCheck.ToUpper()}");
}
else
{
    Console.WriteLine("Using a null check: No title was available.");
}

static string? GetTrustedTitle()
{
    return "monthly report";
}

static string? GetOptionalTitle()
{
    return null;
}
