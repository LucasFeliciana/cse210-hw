using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1 - Customer in the USA
        Address address1 = new Address(
            "123 Main Street", "Naperville", "Illinois", "USA"
        );

        Customer customer1 = new Customer("John Smith", address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Keyboard", "P001", 30.00, 2));
        order1.AddProduct(new Product("Mouse", "P002", 15.00, 1));
        order1.AddProduct(new Product("Monitor", "P003", 150.00, 1));

        // Order 2 - Customer outside the USA
        Address address2 = new Address(
            "456 Rua Central", "Joinville", "Santa Catarina", "Brazil"
        );

        Customer customer2 = new Customer("Maria Silva", address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Headphones", "P004", 50.00, 1));
        order2.AddProduct(new Product("Webcam", "P005", 40.00, 2));

        // Display Order 1
        Console.WriteLine("===== ORDER 1 =====");
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.GetShippingLabel());

        Console.WriteLine($"Total Price: ${order1.GetTotalPrice():F2}");
        Console.WriteLine();

        // Display Order 2
        Console.WriteLine("===== ORDER 2 =====");
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.GetShippingLabel());

        Console.WriteLine($"Total Price: ${order2.GetTotalPrice():F2}");
    }
}
