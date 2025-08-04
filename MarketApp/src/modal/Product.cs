using System;
using System.Collections.Generic;


abstract class Product{
    public string Name { get; }
    public double Price { get; private set; }
    public int Quantity { get; private set; }

    protected Product(string name, double price, int quantity = 0)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public void AddStock(int amount) => Quantity += amount;

    public bool RemoveStock(int amount)
    {
        if (amount > Quantity) return false;
        Quantity -= amount;
        return true;
    }

    public abstract string GetProductType();
}