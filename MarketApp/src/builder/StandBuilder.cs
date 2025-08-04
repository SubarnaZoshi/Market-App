class StandBuilder
{
    private Stand stand;

    public StandBuilder SetStandName(string name)
    {
        stand = new Stand(name);
        return this;
    }

    public StandBuilder AddProduct(string type, string name, double price, int quantity)
    {
        var product = ProductFactory.CreateProduct(type, name, price, quantity);
        stand.AddProduct(product);
        return this;
    }
    
    public StandBuilder AssignFarmer(string name, string contact)
    {
        var farmer = new Farmer(name, contact);
        stand.AssignFarmer(farmer);
        return this;
    }
    
    public bool AddStock(string productName, int quantity)
    {
        var product = stand.FindProduct(productName);
        if (product == null) return false;

        product.AddStock(quantity);
        return true;
    }

    public bool BuyProduct(string productName, int quantity)
    {
        var product = stand.FindProduct(productName);
        return product?.RemoveStock(quantity) ?? false;
    }

    public Stand Build()
    {
        return stand;
    }
}