using System;
using System.Collections.Generic;

class Market
{
    private List<Stand> stands = new List<Stand>();

    public void AddStand(Stand stand)
    {
        stands.Add(stand);
    }

    public void DisplayMarket()
    {
        foreach (var stand in stands)
        {
            stand.DisplayProducts();
            Console.WriteLine();
        }
    }
    
    public List<Stand> SearchProduct(string productName)
{
    var matchingStands = new List<Stand>();

    foreach (var stand in stands)
    {
        var product = stand.FindProduct(productName);
        if (product != null)
        {
            matchingStands.Add(stand);
        }
    }

    return matchingStands;
}
    
    
    public bool ShopProduct(string standName, string productName, int quantity)
    {
            var stand = stands.Find(s => s.Name.Equals(standName, StringComparison.OrdinalIgnoreCase));
            return stand?.BuyProduct(productName, quantity) ?? false;
    }

}
