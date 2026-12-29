using IATec.Shared.Application.Wrappers;

var filter = new ProductFilter
{
    Search = "monitor",
    Page = 0,
    Limit = 20,
    OrderBy = nameof(Product.Name),
    OrderDirection = "asc"
};

var page = Page<Product>.Set(
    length: 2,
    rows:
    [
        new Product(1, "Monitor A"),
        new Product(2, "Monitor B")
    ]);

Console.WriteLine($"Filtro: {filter.Search}");
Console.WriteLine($"Página: {filter.Page}, limite: {filter.Limit}");
Console.WriteLine($"Total: {page.Length}, itens: {page.Rows.Count}");

public sealed class ProductFilter : FilterParams
{
    public string? Search { get; set; }
}

public sealed record Product(int Id, string Name);
