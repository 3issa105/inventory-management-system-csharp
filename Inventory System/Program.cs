namespace Inventory_System
{
    internal class Program
    {
        const int NumOfProducts = 50;
        static string[,] inventory = new string[NumOfProducts, 3];
        static int ProductCount = 0;
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Welcome TO The System");
                Console.WriteLine("==================================");
                Console.WriteLine("1- Add Product");
                Console.WriteLine("2- Update Product");
                Console.WriteLine("3- View Products"); //(ID, Name, Quantity, Price)
                Console.WriteLine("4- Exit");

                int userinput = int.Parse(Console.ReadLine()!);

                switch (userinput)
                {
                    case 1:
                        AddProduct();
                        break;
                    case 2:
                        UpdateProduct();
                        break;
                    case 3:
                        ViewProducts();
                        break;
                    case 4:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        private static void AddProduct()
        {
            if (ProductCount >= NumOfProducts)
            {
                Console.WriteLine("Product List is Full rightnow");
                return;
            }

            Console.WriteLine("Enter Product Name");
            string ProductName = Console.ReadLine()!;

            Console.WriteLine("Enter Product Quantity");
            int ProductQuantity = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Product Price");
            decimal ProductPrice = decimal.Parse(Console.ReadLine()!);

            inventory[ProductCount, 0] = ProductName;
            inventory[ProductCount, 1] = ProductQuantity.ToString();
            inventory[ProductCount, 2] = ProductPrice.ToString();
            ProductCount++;

            Console.WriteLine("Product Added Successfully");
        }

        private static void UpdateProduct()
        {
            Console.WriteLine("Enter Product Name ");
            string SearchedProduct = Console.ReadLine()!;
            int ProductId = -1;

            if (ProductCount > 0)
            {
                for(int i = 0; i < ProductCount; i++)
                {
                    if (inventory[i, 0] == SearchedProduct)
                    {
                        ProductId = i;
                        break;
                    }
                }
                if (ProductId != -1)
                {
                    Console.WriteLine("Write the new Quantity!");
                    string NewQuantity = Console.ReadLine()!;

                    inventory[ProductId, 1] = NewQuantity;
                    Console.WriteLine("Product Updated Successfully!");
                }
            }
        }

        private static void ViewProducts()
        {
            Console.WriteLine("ProductCount List");
            if (ProductCount > 0)
            {
                Console.WriteLine();
                for (int i = 0; i < ProductCount; i++)
                {
                    Console.WriteLine($"Product ID :{i} Product Name :{inventory[i, 0]} Product Quantity :{inventory[i, 1]} Product Price :{inventory[i, 2]}");
                }
            }
            else
            {
                Console.WriteLine("Product List is Empty!");
            }
        }
    }
    
}
