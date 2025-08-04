
SetUpMarket();

static void SetUpMarket() {
    var stand1 = new StandBuilder()
        .SetStandName("Green Stand")
        .AssignFarmer("Tylor Adam", "adams@farmers.com")
        .AddProduct("vegetable", "Tomato", 2.5, 50)
        .AddProduct("fruit", "Apple", 3.0, 30)
        .AddProduct("vegetable", "Potatos", 2, 50)
        .AddProduct("fruit", "Orange", 2.5, 30)
        .AddProduct("vegetable", "Beans", 2, 50)
        .AddProduct("fruit", "Pear", 3.0, 30)
        .Build();

    var stand2 = new StandBuilder()
        .SetStandName("Fresh Picks")
        .AssignFarmer("Barry Admas", "rbarry@agro.net")
        .AddProduct("fruit", "Banana", 1.2, 60)
        .AddProduct("vegetable", "Carrot", 1.0, 40)
        .Build();

    var market = new MarketBuilder()
        .AddStand(stand1)
        .AddStand(stand2)
        .Build();

    market.DisplayMarket();

    Console.WriteLine("Searching for Apple...");
    var productsStands = market.SearchProduct("Apple");
    Console.WriteLine("Stands that have Apple:");
    foreach (var stand in productsStands)
    {   
    Console.WriteLine($"- {stand.Name}");
    }

    Console.WriteLine("Buying 10 Apples from Green Stand...");
    bool updated = market.ShopProduct("Green Stand","Apple", 10);
    Console.WriteLine(updated ? "Stock updated." : "Insufficient stock or product not found.");
    
    market.DisplayMarket();
}


