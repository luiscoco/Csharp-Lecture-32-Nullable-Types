string? name = null;

// ?? uses "Guest" when name is null, which helps avoid null-related problems.
string displayName = name ?? "Guest";

Console.WriteLine($"Name to show: {displayName}");
