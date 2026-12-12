using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Princeton Ct", "Rexburg",
            "Idaho", "USA");

        Customer customer1 = new Customer(
            "D Olsen", address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product(
            "Keyboard", "P101", 30.00m, 2));

        order1.AddProduct(new Product(
            "Mouse", "P025", 15.00m, 1));

        Address address2 = new Address(
            "32 Main St", "Toronto",
            "Ontario", "Canada");

        Customer customer2 = new Customer(
            "Sara Torque", address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product(
            "Play Station 5", "P505", 150.00m, 1));

        order2.AddProduct(new Product(
            "USB Cable", "P137", 10.00m, 3));

        order2.AddProduct(new Product(
            "Headphones", "P115", 25.00m, 2));

        List<Order> orders = new List<Order>();

        orders.Add(order1);
        orders.Add(order2);

        foreach (Order order in orders)
        {
            Console.WriteLine("Packing Label:");
            Console.WriteLine(order.GetPackingLabel());

            Console.WriteLine("Shipping Label:");
            Console.WriteLine(order.GetShippingLabel());

            Console.WriteLine(
                $"Total Price: ${order.GetTotalCost():F2}");

            Console.WriteLine("------------------------");
        }
    }
}