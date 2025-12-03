
using System.Collections;
using System.Collections.Generic;

namespace My_Oral_Data_StuctureProject

{
  
    internal class Program
    {
        static ArrayList Products = new ArrayList();     
        static Queue OrdersQueue = new Queue();         
        static Stack UndoStack = new Stack();
        static int productCount = 0;
        static int orderCount = 0;

        static void Main(string[] args)
        {

            SeedProducts();

            while (true)
            {
                Console.WriteLine("\n=== SHOP MANAGEMENT SYSTEM ===");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Create Order");
                Console.WriteLine("4. Process Next Order");
                Console.WriteLine("5. Undo Last Action");
                Console.WriteLine("6. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1": ViewProducts(); break;
                    case "2": AddProduct(); break;
                    case "3": CreateOrder(); break;
                    case "4": ProcessOrder(); break;
                    case "5": Undo(); break;
                    case "6": return;
                    default: Console.WriteLine("Invalid option!"); break;
                }
            }

        }
        static void SeedProducts()
        {
            Products.Add(new Product(++productCount, "Lotion", 230.0));
            Products.Add(new Product(++productCount, "Mobile", 10000.0));
            Products.Add(new Product(++productCount, "Laptop", 25000.0));
        }
        static void ViewProducts()
        {
            Console.WriteLine("=== Available Products ===");
            foreach (Product p in Products)
                Console.WriteLine($"ID: {p.Id} | {p.Name} | ${p.Price}");
        }
        static void AddProduct()
        {
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();

            Console.Write("Enter price: ");
            double price = double.Parse(Console.ReadLine());

            Product p = new Product(++productCount, name, price);

            Products.Add(p);

            UndoStack.Push($"DELETE_PRODUCT:{p.Id}");

            Console.WriteLine("Product added successfully!");
        }
        static Product FindProduct(int id)
        {
            foreach (Product p in Products)
                if (p.Id == id)
                    return p;

            return null;
        }
        static void CreateOrder()
        {
            Order order = new Order();
            order.OrderId = ++orderCount;

            while (true)
            {
                Console.Write("Enter product ID to add (0 to finish): ");
                int id = int.Parse(Console.ReadLine());
                if (id == 0) break;

                Product p = FindProduct(id);

                if (p != null)
                {
                    order.Items.Add(p);
                    order.TotalPrice += p.Price;
                    Console.WriteLine("Added to order.");
                }
                else
                {
                    Console.WriteLine("Product not found!");
                }
            }

            if (order.Items.Count > 0)
            {
                OrdersQueue.Enqueue(order);
                UndoStack.Push($"DELETE_ORDER:{order.OrderId}");
                Console.WriteLine($"Order #{order.OrderId} created with total: ${order.TotalPrice}");
            }
        }
        static void ProcessOrder()
        {
            if (OrdersQueue.Count == 0)
            {
                Console.WriteLine("No orders to process.");
                return;
            }

            Order order = (Order)OrdersQueue.Dequeue();

            Console.WriteLine($"Processing Order #{order.OrderId}...");
            Console.WriteLine($"Total Price: ${order.TotalPrice}");
            Console.WriteLine("Order Completed!");
        }
         static void Undo()
        {
            if (UndoStack.Count == 0)
            {
                Console.WriteLine("Nothing to undo.");
                return;
            }

            string action = (string)UndoStack.Pop();
            string[] parts = action.Split(':');

            if (parts[0] == "DELETE_PRODUCT")
            {
                int id = int.Parse(parts[1]);

                for (int i = 0; i < Products.Count; i++)
                {
                    Product p = (Product)Products[i];
                    if (p.Id == id)
                    {
                        Products.RemoveAt(i);
                        Console.WriteLine("Undo: Product removed.");
                        return;
                    }
                }
            }
            else if (parts[0] == "DELETE_ORDER")
            {
                Console.WriteLine("Undo: Order removed (cannot restore details in this simple version).");
            }
        }


    }

}
