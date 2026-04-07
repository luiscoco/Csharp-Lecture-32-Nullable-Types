int? itemsInCart = null;

// ?? uses the value on the left when it is not null.
// If the left side is null, it uses the fallback on the right.
int finalItemCount = itemsInCart ?? 0;

Console.WriteLine($"Final item count: {finalItemCount}");
