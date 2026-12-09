
using System;
using System.Collections.Generic;
using System.Linq;

namespace HCL_Module2_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90, IsDelivered = true }
            };

            // 1. Display all orders
            Console.WriteLine("ALL ORDERS");
            orders.ForEach(o =>
                Console.WriteLine($"{o.OrderId} - {o.CustomerName} - {o.Category} - Rs.{o.TotalAmount} - Delivered: {o.IsDelivered}")
            );

            // 2. Get delivered orders
            Console.WriteLine("\nDELIVERED ORDERS");

            var deliveredOrders = orders
                .Where(o => o.IsDelivered == true)
                .ToList();

            deliveredOrders.ForEach(o =>
                Console.WriteLine($"{o.CustomerName} - Rs.{o.TotalAmount}")
            );

            // 3. Get orders above Rs.500
            Console.WriteLine("\nORDERS ABOVE Rs.500");

            var highValueOrders = orders
                .Where(o => o.TotalAmount > 500)
                .ToList();

            highValueOrders.ForEach(o =>
                Console.WriteLine($"{o.CustomerName} - Rs.{o.TotalAmount}")
            );

            // 4. Calculate total sales
            Console.WriteLine("\nTOTAL SALES");

            decimal totalSales = orders.Sum(o => o.TotalAmount);

            Console.WriteLine($"Total Sales: Rs.{totalSales}");

            // 5. Calculate category-wise sales
            Console.WriteLine("\nCATEGORY-WISE SALES");

            var categorySales = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(o => o.TotalAmount)
                })
                .ToList();

            categorySales.ForEach(c =>
                Console.WriteLine($"{c.Category}: Rs.{c.Total}")
            );

            // 6. Find the highest-value order
            Console.WriteLine("\nHIGHEST-VALUE ORDER");

            var highestOrder = orders
                .OrderByDescending(o => o.TotalAmount)
                .First();

            Console.WriteLine(
                $"{highestOrder.CustomerName} - Rs.{highestOrder.TotalAmount}"
            );
        }
    }
}
