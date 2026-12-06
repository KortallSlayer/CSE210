
using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        // Create first customer in the USA
        Address address1 = new Address(
            "123 Main Street",
            "Rexburg",
            "Idaho",
            "USA"
        );

        Customer customer1 = new Customer("John Smith", address1);

        // Create first order
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Laptop", "P101", 500, 1));
        order1.AddProduct(new Product("Mouse", "P102", 25, 2));
        order1.AddProduct(new Product("Keyboard", "P103", 40, 1));


        // Create second customer outside the USA
        Address address2 = new Address(
            "45 Maple Road",
            "Toronto",
            "Ontario",
            "Canada"
        );

        Customer customer2 = new Customer("Sarah Johnson", address2);

        // Create second order
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Headphones", "P201", 75, 1));
        order2.AddProduct(new Product("Phone Case", "P202", 15, 3));
        order2.AddProduct(new Product("Charger", "P203", 20, 2));


        // Store orders in a list
        List<Order> orders = new List<Order>();

        orders.Add(order1);
        orders.Add(order2);


        // Display order information
        foreach (Order order in orders)
        {
            Console.WriteLine("==============================");
            Console.WriteLine(order.GetPackingLabel());

            Console.WriteLine(order.GetShippingLabel());

            Console.WriteLine($"Total Price: ${order.GetTotalCost():F2}");

            Console.WriteLine("==============================");
            Console.WriteLine();
        }
    }
}
