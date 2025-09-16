namespace pruebaEJC;

public class Program
{

    // Clase producto
    public class Product()
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int stock { get; set; }
    }
    
    // Main class
    public static void Main(string[] args)
    {
       Menu();

    }
    
    
    // Menu
    public static void Menu()
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\x1b[1m");
            Console.WriteLine(new string('=',30));
            Console.WriteLine($"{"---  MENU  ---",22}");
            Console.WriteLine(new string('=',30));
            Console.Write("\x1b[0m");
            Console.ResetColor();
            Console.WriteLine("1) Listing products. \n2) Searching a product. \n3) Buying a product. \n4) Seeing history. \n0) Exit.");
            Console.Write("Write your option: ");
            if (!int.TryParse(Console.ReadLine(), out int option))
            {
                Console.WriteLine("Invalid option. Please enter a number between 0 and 4.");
            }

            switch (option)
            {
                case 1:
                    Console.WriteLine("ListingProducts();");
                    break;
                case 2:
                    Console.WriteLine("SearchignProducts();");
                    break;
                case 3: 
                    Console.WriteLine("BuyingProducts();");
                    break;
                case 4:
                    Console.WriteLine("SeeyingHistory();");
                    break;
                case 0:
                    Console.WriteLine("\nExiting to the system...");
                    return;
                default:
                    Console.WriteLine("Error");
                    break;
            }
        }
        
    }
    
}