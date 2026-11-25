using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("4827 Maplewood Drive", "Portland", "Oregon", "USA");
        Customer customer1 = new Customer("Ethan Mitchell", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Headphones", "US-P001", 29.99, 1));
        order1.AddProduct(new Product("Mechanical Keyboard", "US-P002", 45.40, 2));

        Address address2 = new Address("27 Sampaguita Street", "Antipolo", "Rizal", "Philippines");
        Customer customer2 = new Customer("Miguel Santos", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Bluetooth Speaker", "PH-P001", 15.00, 1));
        order2.AddProduct(new Product("Guitar Strings", "PH-002", 6.20, 3));

        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order1.GetTotalCost():F2}");
        Console.WriteLine();

        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order2.GetTotalCost():F2}");
    }
}