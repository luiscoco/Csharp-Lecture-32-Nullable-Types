// int? is a nullable value type. It can store a normal int or null.
int? luckyNumber = null;
Console.WriteLine($"After assigning null: {DisplayValue(luckyNumber)}");

luckyNumber = 42;
Console.WriteLine($"After assigning a number: {DisplayValue(luckyNumber)}");

static string DisplayValue(int? value)
{
    return value?.ToString() ?? "null";
}
