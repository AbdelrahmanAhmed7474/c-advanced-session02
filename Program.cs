using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

List<Product> catalog = new()
{
    new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
    new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
    new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
    new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
    new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
    new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
    new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
    new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
    new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
    new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
};

// Task 01: Smart Product Search
PrintSearchResults("Electronics", SearchProducts(catalog, product => product.Category == "Electronics"));
PrintSearchResults("Under $50", SearchProducts(catalog, product => product.Price < 50));
PrintSearchResults("In Stock", SearchProducts(catalog, product => product.Stock > 0));
PrintSearchResults("Clothing Under $100", SearchProducts(catalog, product =>
    product.Category == "Clothing" && product.Price < 100));

// Func<Product, bool> lets the caller supply a condition that returns true for a match.
static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
{
    return products.Where(filter).ToList();
}

static void PrintSearchResults(string title, List<Product> products)
{
    Console.WriteLine($"--- {title} ---");
    PrintReport(products, product => Console.WriteLine($"{product.Name} - ${product.Price} (Stock: {product.Stock})"));
    Console.WriteLine();
}

// Task 03.1: Print Reports
Console.WriteLine("--- Short Report ---");
PrintReport(catalog, product => Console.WriteLine($"{product.Name} - ${product.Price}"));
Console.WriteLine();

Console.WriteLine("--- Detailed Report ---");
PrintReport(catalog, product => Console.WriteLine(
    $"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock: {product.Stock}"));
Console.WriteLine();

// Action<Product> handles each product without returning a value.
static void PrintReport(List<Product> products, Action<Product> printProduct)
{
    foreach (Product product in products)
    {
        printProduct(product);
    }
}

// Task 03.2: Transform Products
Console.WriteLine("--- Summary List ---");
List<string> summaries = TransformProducts(catalog, product => $"{product.Name} (${product.Price})");
foreach (string summary in summaries)
{
    Console.WriteLine(summary);
}
Console.WriteLine();

Console.WriteLine("--- Price Labels ---");
List<string> labels = TransformProducts(catalog, product => product.Price > 100 ? "Expensive!" : "Affordable");
for (int index = 0; index < labels.Count; index++)
{
    Console.WriteLine($"{catalog[index].Name}: {labels[index]}");
}
Console.WriteLine();

// Func<Product, TResult> returns a transformed value for each product.
static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
{
    return products.Select(transform).ToList();
}

// Task 03.3: Filter Products
Console.WriteLine("--- Low-Stock Alert ---");
List<Product> lowStockProducts = FilterProducts(catalog, product => product.Stock < 20);
PrintReport(lowStockProducts, product => Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!"));

// Predicate<Product> tests whether each product should be included in the result.
static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
{
    return products.FindAll(condition);
}
