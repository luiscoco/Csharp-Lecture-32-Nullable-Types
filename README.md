# Lecture 32 Practice Prompts: Nullable Types

This folder contains 15 small .NET 10 console apps. Each project focuses on one nullable-types concept in C# and keeps the code beginner-friendly.

All projects target `net10.0` and use nullable analysis. You can run any example by using:

```powershell
dotnet run --project .\01-BasicNullableValueType\
```

You can replace the folder name with any of the other project folders.

## Projects Overview

1. `01-BasicNullableValueType`
2. `02-IntQuestionAndNullableOfInt`
3. `03-HasValueAndValue`
4. `04-NullCoalescingDefaultValue`
5. `05-NullableReferenceTypeString`
6. `06-ValueTypesVsReferenceTypes`
7. `07-SafeNullableInputHandling`
8. `08-NullCoalescingWithNullableString`
9. `09-NullForgivingOperator`
10. `10-PreferChecksOverNullForgiving`
11. `11-OptionalDataModel`
12. `12-FindTheBugExercise`
13. `13-RefactoringUnsafeNullHandling`
14. `14-InterviewStyleExplanation`
15. `15-RealWorldMiniProject`

## 1. Basic nullable value type

Folder: `01-BasicNullableValueType`

```csharp
int? luckyNumber = null;
Console.WriteLine($"After assigning null: {DisplayValue(luckyNumber)}");

luckyNumber = 42;
Console.WriteLine($"After assigning a number: {DisplayValue(luckyNumber)}");
```

Explanation:
- `int?` means "nullable integer."
- The variable starts as `null`, then changes to a real number.
- This demonstrates that nullable value types can hold either a normal value or no value.

## 2. `int?` and `Nullable<int>`

Folder: `02-IntQuestionAndNullableOfInt`

```csharp
int? shortFormNumber = 10;
Nullable<int> longFormNumber = 20;

Console.WriteLine($"int? variable: {shortFormNumber}");
Console.WriteLine($"Nullable<int> variable: {longFormNumber}");
```

Explanation:
- `int?` is the short form.
- `Nullable<int>` is the long form.
- Both mean exactly the same thing: an `int` that can also be `null`.

## 3. Checking with `HasValue` and `Value`

Folder: `03-HasValueAndValue`

```csharp
int? score = null;

if (score.HasValue)
{
    Console.WriteLine($"Score: {score.Value}");
}
else
{
    Console.WriteLine("No value");
}
```

Explanation:
- `HasValue` tells you whether the nullable integer currently contains a real number.
- `Value` gives you the stored number.
- Checking first is important because `Value` throws an exception if the variable is `null`.

## 4. Using `??` for default values

Folder: `04-NullCoalescingDefaultValue`

```csharp
int? itemsInCart = null;
int finalItemCount = itemsInCart ?? 0;

Console.WriteLine($"Final item count: {finalItemCount}");
```

Explanation:
- `??` is the null-coalescing operator.
- If `itemsInCart` is not `null`, that value is used.
- If it is `null`, the fallback value `0` is used instead.

## 5. Nullable reference type with `string?`

Folder: `05-NullableReferenceTypeString`

```csharp
#nullable enable

string? name = null;
Console.WriteLine($"Name when it is null: {DisplayText(name)}");

name = "Elena";
Console.WriteLine($"Name after assigning text: {DisplayText(name)}");
```

Explanation:
- `string?` means the variable is allowed to be `null`.
- This is different from plain `string`, which is meant to hold actual text.
- The example shows both the missing-text state and the real-text state.

## 6. Value types vs reference types

Folder: `06-ValueTypesVsReferenceTypes`

```csharp
int age = 30;
int? optionalAge = null;
string name = "Sofia";
string? nickname = null;
```

Explanation:
- `int` is a value type and cannot be `null`.
- `int?` is a nullable value type and can be `null`.
- `string` is a reference type that should contain text.
- `string?` is a nullable reference type and can be `null`.

## 7. Safe nullable input handling

Folder: `07-SafeNullableInputHandling`

```csharp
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
```

Explanation:
- This project treats age as optional input.
- Blank input becomes `null`.
- Valid numeric input becomes a real `int` stored in `int?`.
- `TryParse` is used so invalid input does not crash the program.

## 8. `??` with nullable reference types

Folder: `08-NullCoalescingWithNullableString`

```csharp
string? name = null;
string displayName = name ?? "Guest";

Console.WriteLine($"Name to show: {displayName}");
```

Explanation:
- `name` may be `null`.
- `??` gives a safe fallback value of `"Guest"`.
- This avoids problems that happen when code expects a string but gets `null`.

## 9. Demonstrating `!` carefully

Folder: `09-NullForgivingOperator`

```csharp
string? title = GetTitle();
Console.WriteLine($"Title length: {title!.Length}");
```

Explanation:
- `!` is the null-forgiving operator.
- It tells the compiler to stop warning about possible `null` values.
- It does not add runtime safety.
- The project includes comments warning that `!` should be used carefully.

## 10. Best practice: prefer checks over `!`

Folder: `10-PreferChecksOverNullForgiving`

```csharp
string? titleWithBang = GetTrustedTitle();
Console.WriteLine($"Using !: {titleWithBang!.ToUpper()}");

string? titleWithCheck = GetOptionalTitle();

if (titleWithCheck is not null)
{
    Console.WriteLine($"Using a null check: {titleWithCheck.ToUpper()}");
}
else
{
    Console.WriteLine("Using a null check: No title was available.");
}
```

Explanation:
- The first part uses `!` to suppress warnings.
- The second part uses a normal null check.
- The example shows that checks are usually safer and easier to understand.

## 11. Optional data model

Folder: `11-OptionalDataModel`

```csharp
class Customer
{
    public required string FullName { get; init; }
    public string? PhoneNumber { get; init; }
}
```

Explanation:
- `FullName` is required and must contain a real string.
- `PhoneNumber` is optional, so it uses `string?`.
- This mirrors real-world cases where some data may be missing in forms, APIs, or databases.

## 12. Find the bug exercise

Folder: `12-FindTheBugExercise`

```csharp
/*
Example 1: int?
int? score = null;
Console.WriteLine(score.Value);
*/
```

Explanation:
- This project is a practice file rather than a normal runtime demo.
- It contains three commented examples with nullability mistakes.
- Each bad example is followed by an answer key in comments.
- The examples cover `int?`, `string?`, and misuse of `!`.

## 13. Refactoring unsafe null handling

Folder: `13-RefactoringUnsafeNullHandling`

```csharp
Console.WriteLine("Unsafe version:");
ShowUnsafeVersion(null, null);

Console.WriteLine();
Console.WriteLine("Safer refactored version:");
ShowSafeVersion(null, null);
```

Explanation:
- The first version uses unsafe assumptions and risks null-related failures.
- The refactored version uses `string?`, `int?`, null checks, and `??`.
- This helps show why safer code is easier to maintain and reason about.

## 14. Interview-style explanation

Folder: `14-InterviewStyleExplanation`

```csharp
int? optionalScore = null;
string? optionalNickname = null;

int scoreToShow = optionalScore ?? 0;
string nicknameToShow = optionalNickname ?? "Guest";
```

Explanation:
- This project is shaped like a short interview answer.
- It includes one `int?` example, one `string?` example, and one `??` example.
- It ends with a plain-English summary that can help with interview preparation.

## 15. Final real-world mini project

Folder: `15-RealWorldMiniProject`

```csharp
class OrderProfile
{
    public required string CustomerName { get; init; }
    public int? LoyaltyPoints { get; init; }
    public string? DeliveryInstructions { get; init; }
}
```

Explanation:
- This project uses a more realistic object with optional numeric and text fields.
- `LoyaltyPoints` uses `int?` because it may be missing.
- `DeliveryInstructions` uses `string?` because it may be missing.
- The program uses `??` and a safe null check to display friendly fallback output.

## Study Tips

- Compare projects 1 through 4 to understand nullable value types.
- Compare projects 5, 6, and 8 to understand nullable reference types.
- Compare projects 9 and 10 to see why `!` should be used carefully.
- Use projects 11, 13, and 15 to connect nullability to real applications.
