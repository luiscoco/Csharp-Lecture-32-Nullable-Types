// Nullable types let you represent missing data in a safe, readable way.
int? optionalScore = null;
string? optionalNickname = null;

// ?? provides a fallback when the nullable value is missing.
int scoreToShow = optionalScore ?? 0;
string nicknameToShow = optionalNickname ?? "Guest";

Console.WriteLine($"int? example: {optionalScore?.ToString() ?? "null"}");
Console.WriteLine($"string? example: {optionalNickname ?? "null"}");
Console.WriteLine($"?? example with int?: {scoreToShow}");
Console.WriteLine($"?? example with string?: {nicknameToShow}");

// Interview summary:
// Nullable types are useful because they let us represent optional or missing data
// without pretending every value always exists.
Console.WriteLine("Summary: Nullable types let C# represent missing values safely and make null handling clearer.");
