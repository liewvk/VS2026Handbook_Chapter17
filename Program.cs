var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var products = new List<Product> { new(1, "Pen", 1.5m) };
app.MapGet("/products", () => products);
app.MapGet("/products/{id:int}", (int id) =>
products.FirstOrDefault(p => p.Id == id) is { } item
? Results.Ok(item) : Results.NotFound());
app.MapPost("/products", (Product product) =>
{
    products.Add(product);
    return Results.Created($"/products/{product.Id}", product);
});
app.Run();
record Product(int Id, string Name, decimal Price);
