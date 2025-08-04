using System;
using System.Collections.Generic;

class Stand
{
    public string Name { get; }
    public Farmer AssignedFarmer { get; private set; }
    private List<Product> products = new List<Product>();

    public Stand(string name)
    {
        Name = name;
    }

    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public void AssignFarmer(Farmer farmer)
    {
        AssignedFarmer = farmer;
    }

    public void DisplayProducts()
    {
        Console.WriteLine($"Stall: {Name}");
        if (AssignedFarmer != null)
        {
            Console.WriteLine($"  Managed by: {AssignedFarmer}");
        }
        foreach (var product in products)
        {
            Console.WriteLine($"- {product.GetProductType()}: {product.Name} (${product.Price}) - {product.Quantity}");
        }
    }
    public Product? FindProduct(string name)
{
    return products.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}
    
    public bool BuyProduct(string productName, int quantity)
    {
        var product = FindProduct(productName);
        return product?.RemoveStock(quantity) ?? false;
    }
}