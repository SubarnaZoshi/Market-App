class ProductFactory
{
    public static Product CreateProduct(string type, string name, double price, int quantity = 0)
{
    return type.ToLower() switch
    {
        "vegetable" => new Vegetable(name, price, quantity),
        "fruit" => new Fruit(name, price, quantity),
        _ => throw new ArgumentException("Unknown product type.")
    };
}
}