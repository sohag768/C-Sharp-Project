﻿using System;
interface IPerson
{
    void ShowInfo();
}
class Restaurant
{
    public string RestaurantName;
    public double FoodRating;
    public double CustomerRating;
    public double StaffRating;

    // Constructor
    public Restaurant(string restaurantName,double foodRating,double customerRating,double staffRating)
    {
        RestaurantName = restaurantName;
        FoodRating = foodRating;
        CustomerRating = customerRating;
        StaffRating = staffRating;
    }

    // Method to show details
    public void ShowDetails()
    {
        Console.WriteLine("\nRestaurant Name: " + RestaurantName);
        Console.WriteLine("Food Rating: " + FoodRating);
        Console.WriteLine("Customer Rating: " + CustomerRating);
        Console.WriteLine("Staff Rating: " + StaffRating);
    }
}
class MenuItem
{
    public int Id;
    public string Name;
    public double Price;

    // Constructor
    public MenuItem(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    // Method to show item info
    public void ShowItem()
    {
        Console.WriteLine("Item Name: " + Name + " | Price: " + Price);
    }
}
class Person
{
    public string Name;
    public string Phone;

    public Person(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }
}
class Employee : Person, IPerson
{
    public int EmployeeId;
    public string Role;

    public Employee(int id, string name, string phone, string role)
        : base(name, phone)
    {
        EmployeeId = id;
        Role = role;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Employee: {Name}, Role: {Role}");
    }

    public static void CompanyPolicy()
    {
        Console.WriteLine("\nEmployees must follow restaurant rules.\n");
    }
}
class Customer : Person, IPerson
{
    public int CustomerId;

    public Customer(int id, string name, string phone)
        : base(name, phone)
    {
        CustomerId = id;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"\nCustomer: {Name}, Phone: {Phone}");
    }
}
class Order
{
    public MenuItem[] Items;
    public int Count;
    public double TotalPrice;

    // Constructor (max 5 items)
    public Order()
    {
        Items = new MenuItem[5];
        Count = 0;
        TotalPrice = 0;
    }

    // Add item to order
    public void AddItem(MenuItem item)
    {
        if (Count < 5)
        {
            Items[Count] = item;
            TotalPrice += item.Price;
            Count++;
        }
    }

    // Show order details
    public void ShowOrderDetails()
    {
        Console.WriteLine("Ordered Items:");
        for (int i = 0; i < Count; i++)
        {
            Console.WriteLine("- " + Items[i].Name + " | Price: " + Items[i].Price);
        }
        Console.WriteLine("Total Price: " + TotalPrice);
    }
}
class Program
{
    static void Main(string[] args)
    {
        Restaurant r = new Restaurant("Kiribati Food Restaurant",1.6,1.4,1.3);

        r.ShowDetails();

        Console.WriteLine("\nMenu Item List:\n");
        MenuItem item1 = new MenuItem(1, "Mular Juice", 150);
        MenuItem item2 = new MenuItem(2, "Tiktiki Pizza", 300);
        MenuItem item3 = new MenuItem(3, "Shanda Polao", 220);
        MenuItem item4 = new MenuItem(4, "Fried Noodles", 120);
        MenuItem item5 = new MenuItem(5, "Drinking Water", 50);

        item1.ShowItem();
        item2.ShowItem();
        item3.ShowItem();
        item4.ShowItem();
        item5.ShowItem();

        Console.WriteLine("\nEmployee Details:");
        Employee e1 = new Employee(1, "Aby Sayeed", "015xxxxxxx", "Manager");
        Employee e2 = new Employee(201, "Shakil", "015xxxxxxx", "Waiter");
        Employee e3 = new Employee(202, "Alamin", "015xxxxxxx", "Chef");
        e1.ShowInfo();
        e2.ShowInfo();
        e3.ShowInfo();
        Employee.CompanyPolicy();

        Customer c1 = new Customer(101, "Shahrear", "015xxxxxxx");
        c1.ShowInfo();
        // Order for Shahrear
        Order orderShahrear = new Order();
        orderShahrear.AddItem(item1); // Mular Juice
        orderShahrear.AddItem(item3); // Shanda Polao
        orderShahrear.AddItem(item2); // Tiktiki Pizza
        orderShahrear.ShowOrderDetails();

        Customer c2 = new Customer(102, "Sohag", "015xxxxxxxx");
        c2.ShowInfo();
        // Order for Sohag
        Order orderSohag = new Order();
        orderSohag.AddItem(item5); // Drinking Water
        orderSohag.AddItem(item4); // Fried Noodles
        orderSohag.ShowOrderDetails();
    }
}