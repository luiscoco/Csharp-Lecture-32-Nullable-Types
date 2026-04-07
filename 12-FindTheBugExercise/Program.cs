Console.WriteLine("Open Program.cs and review the three commented nullability exercises.");

/*
Example 1: int?
int? score = null;
Console.WriteLine(score.Value);

Answer key:
The problem is that score is null, so reading Value would throw an exception.
Check score.HasValue first, or use score ?? 0 if a default makes sense.
*/

/*
Example 2: string?
string? name = null;
Console.WriteLine(name.Length);

Answer key:
name may be null, so calling Length directly is unsafe.
Use a null check first, or use name?.Length to read it safely.
*/

/*
Example 3: misuse of !
string? message = null;
Console.WriteLine(message!.ToUpper());

Answer key:
! only hides the compiler warning. If GetMessage() returns null,
the program can still fail at runtime with a NullReferenceException.
Use a proper null check instead of using ! as a shortcut.
*/
