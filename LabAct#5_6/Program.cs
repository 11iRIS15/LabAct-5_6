using System;
using System.Collections.Generic;
using System.Linq;

class MenuItem
{
    public string Name { get; private set; }
    public double Price { get; private set; }
    public bool IsShared { get; private set; }

    public MenuItem(string name, double price, bool isShared = false)
    {
        Name = name;
        Price = price;
        IsShared = isShared;
    }
}

class Diner
{
    public string Name { get; private set; }
    public List<MenuItem> PersonalItems { get; private set; }
    public double TipPercentage { get; private set; }

    public Diner(string name, double tipPercentage = 0)
    {
        Name = name;
        PersonalItems = new List<MenuItem>();
        TipPercentage = tipPercentage;
    }

    public void AddItem(MenuItem item)
    {
        PersonalItems.Add(item);
    }

    public double CalculatePersonalTotal()
    {
        return PersonalItems.Sum(item => item.Price);
    }

    public double CalculateTip(double subtotal)
    {
        return subtotal * (TipPercentage / 100);
    }
}

class RestaurantOrder
{
    private List<MenuItem> allItems;
    private List<Diner> diners;
    private double serviceChargePercentage;

    public RestaurantOrder(double serviceChargePercentage)
    {
        allItems = new List<MenuItem>();
        diners = new List<Diner>();
        this.serviceChargePercentage = serviceChargePercentage;
    }

    public void AddMenuItem(string name, double price, bool isShared = false)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        allItems.Add(new MenuItem(name, price, isShared));
    }

    public void AddDiner(string name, double tipPercentage = 0)
    {
        if (tipPercentage < 0)
            throw new ArgumentException("Tip percentage cannot be negative.");

        diners.Add(new Diner(name, tipPercentage));
    }

    public void AssignItemToDiner(string itemName, string dinerName)
    {
        var item = allItems.FirstOrDefault(i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
        var diner = diners.FirstOrDefault(d => d.Name.Equals(dinerName, StringComparison.OrdinalIgnoreCase));

        if (item == null)
            throw new ArgumentException($"Item '{itemName}' not found.");
        if (diner == null)
            throw new ArgumentException($"Diner '{dinerName}' not found.");

        diner.AddItem(item);
    }

    public void SplitBill()
    {
        // Separate shared and personal items
        var sharedItems = allItems.Where(item => item.IsShared).ToList();
        var personalItems = allItems.Where(item => !item.IsShared).ToList();

        // Calculate shared items total and split equally
        double sharedTotal = sharedItems.Sum(item => item.Price);
        double sharedPerDiner = sharedTotal / diners.Count;

        // Calculate service charge
        double totalBeforeService = allItems.Sum(item => item.Price);
        double serviceCharge = totalBeforeService * (serviceChargePercentage / 100);

        Console.WriteLine("=== BILL SPLIT SUMMARY ===");
        Console.WriteLine($"Total before service charge: ${totalBeforeService:F2}");
        Console.WriteLine($"Service charge ({serviceChargePercentage}%): ${serviceCharge:F2}");
        Console.WriteLine("--------------------------");

        double grandTotal = 0;

        foreach (var diner in diners)
        {
            double personalTotal = diner.CalculatePersonalTotal();
            double sharedPortion = sharedPerDiner;
            double subtotal = personalTotal + sharedPortion;
            double servicePortion = serviceCharge * (subtotal / totalBeforeService);
            double tipAmount = diner.CalculateTip(subtotal + servicePortion);
            double dinerTotal = subtotal + servicePortion + tipAmount;

            grandTotal += dinerTotal;

            Console.WriteLine($"\nDiner: {diner.Name}");
            Console.WriteLine($"  Personal items: ${personalTotal:F2}");
            Console.WriteLine($"  Shared portion: ${sharedPortion:F2}");
            Console.WriteLine($"  Subtotal: ${subtotal:F2}");
            Console.WriteLine($"  Service charge: ${servicePortion:F2}");
            Console.WriteLine($"  Tip ({diner.TipPercentage}%): ${tipAmount:F2}");
            Console.WriteLine($"  TOTAL: ${dinerTotal:F2}");
        }

        Console.WriteLine("\n--------------------------");
        Console.WriteLine($"GRAND TOTAL: ${grandTotal:F2}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        RestaurantOrder order = new RestaurantOrder(15); // 15% service charge

        // Add menu items
        Console.WriteLine("Adding menu items...");
        order.AddMenuItem("Steak", 25.00);
        order.AddMenuItem("Salmon", 22.00);
        order.AddMenuItem("Pasta", 18.00);
        order.AddMenuItem("Salad", 8.00);
        order.AddMenuItem("Bread Basket", 6.00, true); // Shared item
        order.AddMenuItem("Bottle of Wine", 35.00, true); // Shared item

        // Add diners
        Console.WriteLine("Adding diners...");
        order.AddDiner("Alice", 15); // 15% tip
        order.AddDiner("Bob", 10);   // 10% tip
        order.AddDiner("Charlie", 20); // 20% tip

        // Assign items to diners
        Console.WriteLine("Assigning items...");
        order.AssignItemToDiner("Steak", "Alice");
        order.AssignItemToDiner("Salmon", "Bob");
        order.AssignItemToDiner("Pasta", "Charlie");
        order.AssignItemToDiner("Salad", "Alice");
        order.AssignItemToDiner("Salad", "Bob");

        // Split and display the bill
        order.SplitBill();
    }
}
