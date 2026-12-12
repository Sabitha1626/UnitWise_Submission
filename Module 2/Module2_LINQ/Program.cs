
using System;
using System.Collections.Generic;
using System.Linq;

// 1. Order Model
public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

public class Program
{
    public static void Main()
    {
        // 2. Sample Order Data
        List<Order> orders = new List<Order>()
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        // 3. Find delivered orders
        var deliveredOrders = orders
            .Where(o => o.IsDelivered)
            .Select(o => o.OrderId);

        Console.WriteLine("Delivered Orders: " +
            string.Join(", ", deliveredOrders));

        // 4. Find pending orders above 500
        var pendingOrders = orders
            .Where(o => !o.IsDelivered && o.TotalAmount > 500)
            .Select(o => o.CustomerName);

        Console.WriteLine("Pending Orders Above 500: " +
            string.Join(", ", pendingOrders));

        // 5. Calculate total revenue
        decimal totalRevenue = orders.Sum(o => o.TotalAmount);

        Console.WriteLine($"Total Revenue: {totalRevenue:C}");

        // 6. Calculate revenue per category
        var categoryReport = orders
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalOrders = g.Count(),
                TotalRevenue = g.Sum(o => o.TotalAmount)
            })
            .OrderByDescending(x => x.TotalRevenue);

        Console.WriteLine("\nCategory Report:");

        Console.WriteLine(string.Join("\n",
            categoryReport.Select(x =>
                $"{x.Category} - {x.TotalOrders} Orders - {x.TotalRevenue:C}")));

        // 7. Find highest-value order
        var highestOrder = orders
            .OrderByDescending(o => o.TotalAmount)
            .First();

        Console.WriteLine($"\nHighest Order: {highestOrder.OrderId}");
        Console.WriteLine($"Customer: {highestOrder.CustomerName}");
        Console.WriteLine($"Amount: {highestOrder.TotalAmount:C}");

        // 8. Calculate average order value
        decimal averageAmount = orders.Average(o => o.TotalAmount);

        Console.WriteLine($"Average Order Value: {averageAmount:C}");

        // 9. Check pending Electronics orders
        bool pendingElectronics = orders
            .Any(o => o.Category == "Electronics" && !o.IsDelivered);

        Console.WriteLine("Pending Electronics Orders: " + pendingElectronics);
    }
}
