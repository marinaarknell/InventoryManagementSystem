using System;
using System.Collections.Generic;
using System.ComponentModel;  // Needed for List<T>

class InventoryManagement
{
    static List<string> productName = new List<string>();
    static List<int> productStockLevel = new List<int>();
    static List<decimal> productPrice = new List<decimal>();

    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Inventory Management System!");
        do
        {
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Update Product");
            Console.WriteLine("3. View Inventory");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Exit");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    UpdateProduct();
                    break;
                case "3":
                    DisplayInventory();
                    break;
                case "4":
                    RemoveProduct();
                    break;
                case "5":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid input. Please enter 1, 2, 3, 4 or 5");
                    break;
            }

        } while (true);
    }

    static void AddProduct()
    {
        string name = "";
        int stockLevel = 0;
        decimal price = 0;
        bool addingProductStock = true;
        bool addingProductPrice = true;

        Console.Write("Enter name of product: ");
        name = Console.ReadLine();

        while (addingProductStock)
        {
            Console.Write("Enter stocklevel: ");
            if(int.TryParse(Console.ReadLine(), out int result))
            {
                stockLevel = result;
                addingProductStock = false;
            }
            else
                Console.WriteLine("Invalid input, please enter a whole number.");
        }

        while (addingProductPrice)
        {
            Console.Write("Enter product price: ");
            if(decimal.TryParse(Console.ReadLine(), out decimal result))
            {
                price = result;
                addingProductPrice = false;
            }
            else
                Console.WriteLine("Invalid input, please enter a number (decimal: ,).");
        }

        productName.Add(name);
        productStockLevel.Add(stockLevel);
        productPrice.Add(price);

        Console.WriteLine("Added product to inventory");
    }

    static void UpdateProduct()
    {
        if (productName.Count == 0)
        {
            Console.WriteLine("Inventory is empty");
            return;
        }

        int index = 0;

        Console.WriteLine("Which product would you like to update?");
        DisplayInventory();

        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int result) && result > 0 && result <= productName.Count)
            {
                index = result;
                break;
            }
            else
                Console.WriteLine("Invalid input");
        }

        bool isUpdating = true;

        while (isUpdating)
        {
            Console.Write("What would you like to update? (Name, Stock, Price) ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "name":
                case "Name":
                    Console.Write("What is the product's new name? ");
                    productName[index - 1] = Console.ReadLine();
                    isUpdating = false;
                    Console.WriteLine("Product is updated");
                    break;
                case "stock":
                case "Stock":
                    Console.Write("How much has been sold/ thrown? ");
                    if (int.TryParse(Console.ReadLine(), out int stockResult))
                    {
                        if (stockResult > productStockLevel[index - 1])
                        {
                            productStockLevel[index - 1] -= stockResult;
                            Console.WriteLine("Product is updated");
                        }
                        else
                            RemoveFromLists(index);
                    }
                    else
                        Console.WriteLine("Invalid input");
                    isUpdating = false;
                    break;
                case "price":
                case "Price":
                    Console.Write("What is the new price? ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal priceResult))
                    {
                        productPrice[index - 1] = priceResult;
                        Console.WriteLine("Product is updated");
                    }
                    else
                        Console.WriteLine("Invalid input");

                    isUpdating = false;
                    break;
                default:
                    Console.WriteLine("Invalid input.");
                    break;
            }
        }

    }

    static void DisplayInventory()
    {
        if (productName.Count == 0)
        {
            Console.WriteLine("Inventory is empty");
            return;
        }

        Console.WriteLine("          || The Inventory ||          ");

        for(int i = 0; i < productName.Count; i++)
        {
            string displayMessage = $"{i+1}. Product: {productName[i]}. Stock level: {productStockLevel[i]}. Product price: {productPrice[i]}"; //add dollars after product price
            Console.WriteLine(displayMessage);
        }
    }

    static void RemoveProduct()
    {
        if (productName.Count == 0)
        {
            Console.WriteLine("Inventory is empty");
            return;
        }

        int index = 0;
        bool isRemoving = true;
        Console.WriteLine("Which product would you like to remove: ");
        DisplayInventory();
        while (isRemoving)
        {
            if (int.TryParse(Console.ReadLine(), out int result) && result > 0 && result <= productName.Count)
            {
                index = result;
                isRemoving = false;
            }
            else
            {
                Console.Write("Invalid input, please enter a valid number: ");
            }
        }

        RemoveFromLists(index);
    }

    static void RemoveFromLists(int listIndex)
    {
        productName.RemoveAt(listIndex - 1);
        productStockLevel.RemoveAt(listIndex - 1);
        productPrice.RemoveAt(listIndex - 1);

        Console.WriteLine("Product removed from list!");
    }
}
