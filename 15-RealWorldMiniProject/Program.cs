OrderProfile order = new()
{
    CustomerName = "Nora Lopez",
    LoyaltyPoints = null,
    DeliveryInstructions = null
};

// Use ?? to provide friendly fallback text when optional data is missing.
string instructionsToShow = order.DeliveryInstructions ?? "No delivery instructions provided.";

Console.WriteLine("Order Profile");
Console.WriteLine($"Customer Name: {order.CustomerName}");
Console.WriteLine($"Delivery Instructions: {instructionsToShow}");

// Use a safe null check before reading the optional numeric field.
if (order.LoyaltyPoints.HasValue)
{
    Console.WriteLine($"Loyalty Points: {order.LoyaltyPoints.Value}");
}
else
{
    Console.WriteLine("Loyalty Points: Not available");
}

// Nullable fields are common in real apps because forms, APIs, and databases
// often have optional values that may be missing.

class OrderProfile
{
    public required string CustomerName { get; init; }
    public int? LoyaltyPoints { get; init; }
    public string? DeliveryInstructions { get; init; }
}
