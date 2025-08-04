using System;
using System.Collections.Generic;
class Vegetable : Product
{
    public Vegetable(string name, double price, int quantity) : base(name, price, quantity) { }

    public override string GetProductType() => "Vegetable";
}