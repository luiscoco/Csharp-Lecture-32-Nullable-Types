Customer customer = new()
{
    FullName = "Maya Patel",
    PhoneNumber = null
};

Console.WriteLine($"Required name: {customer.FullName}");
Console.WriteLine($"Optional phone number: {customer.PhoneNumber ?? "Not provided"}");

// Nullable properties are useful when some data may be missing in a database,
// API response, or form submission.

class Customer
{
    public required string FullName { get; init; }
    public string? PhoneNumber { get; init; }
}
