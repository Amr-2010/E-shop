using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var catalog = JsonSerializer.Deserialize<Product[]>(
    File.ReadAllText(Path.Combine(builder.Environment.ContentRootPath, "catalog.json")),
    new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
var products = catalog.ToDictionary(product => product.Id);
var orderDirectory = builder.Configuration["OrderDirectory"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "orders");
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/products", () => catalog);
app.MapPost("/api/orders", async (Checkout request) =>
{
    if (request.Items is not { Count: > 0 and <= 50 }
        || request.Name?.Trim() is not { Length: >= 2 and <= 100 } name
        || request.Phone?.Trim() is not { Length: >= 7 and <= 25 } phone
        || !phone.All(character => char.IsDigit(character) || "+ -()".Contains(character))
        || phone.Count(char.IsDigit) < 7
        || request.Address?.Trim() is not { Length: >= 8 and <= 300 } address)
        return Results.BadRequest(new { message = "راجع بيانات التوصيل والمنتجات." });

    var lines = new List<OrderLine>();
    var seen = new HashSet<int>();
    foreach (var item in request.Items)
    {
        if (item is null || item.Quantity is < 1 or > 99
            || !seen.Add(item.ProductId) || !products.TryGetValue(item.ProductId, out var product))
            return Results.BadRequest(new { message = "راجع كميات المنتجات في السلة." });
        lines.Add(new(product.Id, product.Name, item.Quantity, product.Price));
    }

    var id = Guid.NewGuid().ToString("N");
    var total = lines.Sum(line => line.Quantity * line.UnitPrice);
    var order = new Order(id, DateTimeOffset.UtcNow, name, phone, address, lines, total);
    Directory.CreateDirectory(orderDirectory);
    var pending = Path.Combine(orderDirectory, id + ".tmp");
    try
    {
        await using (var stream = File.Open(pending, FileMode.CreateNew))
            await JsonSerializer.SerializeAsync(stream, order);
        File.Move(pending, Path.Combine(orderDirectory, id + ".json"));
    }
    finally
    {
        File.Delete(pending);
    }

    return Results.Ok(new { id, total, currency = "EGP" });
});
app.Run();

record Product(int Id, string Name, string Category, decimal Price, string Tone);
record Checkout(string? Name, string? Phone, string? Address, List<CartItem?>? Items);
record CartItem(int ProductId, int Quantity);
record OrderLine(int ProductId, string Name, int Quantity, decimal UnitPrice);
record Order(string Id, DateTimeOffset CreatedAt, string Name, string Phone, string Address,
    List<OrderLine> Lines, decimal Total);
