using System;
using System.Collections.Generic;

class Fruit : Product
{
    public Fruit(string name, double price, int quantity) : base(name, price, quantity) { }

    public override string GetProductType() => "Fruit";
}