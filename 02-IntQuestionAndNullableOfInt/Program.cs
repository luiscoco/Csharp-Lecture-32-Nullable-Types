// int? is the short form for Nullable<int>.
int? shortFormNumber = 10;
Nullable<int> longFormNumber = 20;

Console.WriteLine($"int? variable: {shortFormNumber}");
Console.WriteLine($"Nullable<int> variable: {longFormNumber}");

// Both declarations mean the same thing: an int that can also be null.
Console.WriteLine("Both forms are equivalent nullable integers.");
