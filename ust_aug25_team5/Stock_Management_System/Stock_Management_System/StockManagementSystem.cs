using Stock_Management_System.Service;
using Stock_Management_System.Utils;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Stock_Management_System
{
    public class StockManagementSystem
    {
        static void Main(string[] args)
        {
            //Create a File when .txt not present
            FileStream fs = new FileStream(FileHandler.stockFile, FileMode.OpenOrCreate);
            fs.Close();
            FileStream fs1 = new FileStream(FileHandler.tradeFile, FileMode.OpenOrCreate);
            fs1.Close();

            SQLOperations sqlOperations = new SQLOperations();
            sqlOperations.CreateTable();


            //Calling the Service constructor to initialize
            var service = new StockService();

            //Main loop
            bool noError = true;
            while (noError)
            {
                Console.WriteLine("\n=== Stock Management System ===");
                Console.WriteLine("1. Buy Stock");
                Console.WriteLine("2. View Stocks");
                Console.WriteLine("3. Sell Stock");
                Console.WriteLine("4. Update Stock");
                Console.WriteLine("5. Delete Stock");
                Console.WriteLine("6. Generate Report");
                Console.WriteLine("7. Exit");
                Console.Write("Enter option: ");
                int input = 2;
                try
                {
                    input = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    Console.WriteLine("InValid input");
                }

                switch (input)
                {
                    case 1: 
                    {
                        StockService.BuyStock();
                        break; 
                    }
                    case 2: 
                    {
                        StockService.DisplayStockDetails();
                        break; 
                    }
                    case 3: 
                    { 
                        StockService.SellStock(); 
                        break; 
                    }
                    case 4: 
                    { 
                        StockService.UpdateStock(); 
                        break; 
                    }
                    case 5: 
                    {
                        StockService.DeleteStock();
                        break; 
                    }
                    case 6: 
                    {
                            //StockService.DisplayTradeDetails(); 
                            StockService.ReportGeneration();
                        break; 
                    }
                    case 7: 
                    {
                        noError = false;
                        Console.WriteLine("Application closed successfully");
                        break;
                    }
                    default:
                    {
                        Console.WriteLine("Choose from above options");
                        break;
                    }
                }
            }
        }            
    }
}

