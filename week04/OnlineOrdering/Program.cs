using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: Domestic Customer (USA - $5 Shipping)
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Customer customer1 = new Customer("Jordan Taylor", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Wireless Mechanical Keyboard", "TECH-101", 79.99, 1));
        order1.AddProduct(new Product("USB-C Braided Cable (6ft)", "ACC-204", 12.50, 2));
        order1.AddProduct(new Product("Ergonomic Mouse Pad", "OFF-309", 15.00, 1));

        // Order 2: International Customer (Non-USA - $35 Shipping)
        Address address2 = new Address("14 Adeola Odeku Street", "Victoria Island", "Lagos", "Nigeria");
        Customer customer2 = new Customer("Chinedu Okafor", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Noise-Cancelling Headphones", "AUD-501", 149.99, 1));
        order2.AddProduct(new Product("Portable Laptop Stand", "DESK-112", 34.00, 2));
        order2.AddProduct(new Product("Webcam Privacy Cover (3-Pack)", "SEC-008", 7.50, 1));

        List<Order> orders = new List<Order> { order1, order2 };

        // Display Order Summaries
        Console.WriteLine("==================================================");
        Console.WriteLine("           ONLINE ORDERING SYSTEM REPORT          ");
        Console.WriteLine("==================================================\n");

        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"--- ORDER #{orderNumber} ---");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Order Price: ${order.CalculateTotalPrice():0.00}");
            Console.WriteLine("--------------------------------------------------\n");
            orderNumber++;
        }
    }
}
