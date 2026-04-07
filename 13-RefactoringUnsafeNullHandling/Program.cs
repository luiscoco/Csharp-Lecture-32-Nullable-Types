Console.WriteLine("Unsafe version:");
ShowUnsafeVersion(null, null);

Console.WriteLine();
Console.WriteLine("Safer refactored version:");
ShowSafeVersion(null, null);

static void ShowUnsafeVersion(string? nickname, int? bonusPoints)
{
    // This version assumes values are always present, which is risky.
    try
    {
        Console.WriteLine($"Nickname: {nickname!.ToUpper()}");
        Console.WriteLine($"Bonus points: {bonusPoints!.Value}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unsafe code failed with {ex.GetType().Name}.");
    }
}

static void ShowSafeVersion(string? nickname, int? bonusPoints)
{
    // ?? gives us a fallback when text is missing.
    string displayName = nickname ?? "Guest";
    Console.WriteLine($"Nickname: {displayName.ToUpper()}");

    // A null check makes the numeric value safe to read.
    if (bonusPoints.HasValue)
    {
        Console.WriteLine($"Bonus points: {bonusPoints.Value}");
    }
    else
    {
        Console.WriteLine("Bonus points: Not available");
    }
}
