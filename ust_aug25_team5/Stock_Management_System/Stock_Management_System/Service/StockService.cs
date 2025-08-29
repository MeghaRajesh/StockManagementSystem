using Stock_Management_System.Models;
using Stock_Management_System.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Service
{
    public class StockService
    {
        

        public static List<Stock> stocks = new List<Stock>();
        public static List<string> trades = new List<string>();

        public static SQLOperations sqlOperations = new SQLOperations();
        
        static StockService()
        {
            FileHandler.LoadStocksFromFile(stocks);
            FileHandler.LoadTradesFromFile(trades);
        }
        public static Stock AddStock()
        {
            Stock equityStock = null;
            Stock bondStock = null;
            try
            {
                Console.Write("Enter type of stock (e for Equity/b for Bond): ");
                string type = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Type cannot be empty.");
                if(!(type.Trim().Equals("e") || type.Trim().Equals("b")))
                {
                    throw new ArgumentException("Type must be e for Equity or b for Bond.");
                }

                Console.Write("Enter Stock Id : ");
                int stockId = int.Parse(Console.ReadLine());
                if (stockId < 0) throw new ArgumentException("Stock Id cannot be negative.");
                //Check whether id already exists
                if (stocks.Any(s => s.StockId == stockId))
                {
                    throw new ArgumentException($"Stock with ID {stockId} already exists.");

                }
                Console.Write("Enter Stock Name :");
                string name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");

                Console.Write("Enter quantity : ");
                int qty = int.Parse(Console.ReadLine());
                if (qty < 0) throw new ArgumentException("Quantity cannot be less than 0.");

                Console.Write("Enter Price : ");
                decimal price = decimal.Parse(Console.ReadLine());
                if (price <= 0) throw new ArgumentException("Price must be greater than 0.");

                if (type.Equals("e", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Enter Exchange value : ");
                    string exchange = Console.ReadLine();
                    Stock stock = new EquityStock(stockId, name, qty, price, "Equity", exchange);

                    equityStock = stock;

                    stocks.Add(stock);
                    sqlOperations.InsertToTradeHistoryTable(1, stock, qty);
                    trades.Add($"[BUY] StockId: {stock.StockId}, Name: {stock.Name}, Quantity: {stock.Quantity}, Date: {DateTime.Now}");
                    FileHandler.SaveTradeToFile(trades);

                    sqlOperations.SQLAddition(stock);
                    
                }
                else if (type.Equals("b", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Enter Interest Rate : ");
                    double interest = double.Parse(Console.ReadLine());
                    Stock stock = new BondStock(stockId, name, qty, price, "Bond", interest);
                    
                    bondStock = stock;

                    stocks.Add(stock);
                    sqlOperations.InsertToTradeHistoryTable(1, stock, qty);
                    trades.Add($"[BUY] StockId: {stock.StockId}, Name: {stock.Name}, Quantity Bought: {stock.Quantity}, Date: {DateTime.Now}");
                    FileHandler.SaveTradeToFile(trades);

                    sqlOperations.SQLAddition(stock);
                }
                else
                {
                    throw new ArgumentException("Invalid stock type. Please enter 'Equity' or 'Bond'.");
                }

                FileHandler.SaveStockToFile(stocks);
                Console.WriteLine("Stock added to File successfully!\n");


                
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input format. Please enter numbers where required.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}\n");
            }

            if (equityStock != null) {
                return equityStock;
            }
            else
            {
                return bondStock;
            }
        }

        public static void DisplayStockDetails()
        {
            foreach (Stock stk in stocks)
            {
                Console.WriteLine(stk.DisplayDetailsInFormat());
            }
        }

        public static void DisplayTradeDetails()
        {
            foreach (string trade in trades)
            {
                Console.WriteLine(trade);
            }
        }

        public static void BuyStock()
        {
            if (stocks.Count == 0)
            {
                Console.WriteLine("your stocks are empty!, try to add");
                StockService.AddStock();
            }
            else
            {
                try
                {
                    DisplayStockDetails();
                    Console.Write("Enter Stock ID to buy [to buy new stock enter '0']: ");
                    if (!int.TryParse(Console.ReadLine(), out int stockId))
                    {
                        Console.WriteLine("Invalid stock ID format.");
                        return;
                    }
                    if (stockId == 0)
                    {
                        AddStock();
                        return;
                    }

                    Stock stockToBuy = stocks.FirstOrDefault(s => s.StockId == stockId);
                    if (stockToBuy == null)
                    {
                        //FileHandlar.LoadStockFromFile();
                        //FileHandler.LoadStocksFromFile(stocks);
                        throw new InvalidStockID("Stock with the given ID does not exist.");
                        //Console.WriteLine("Stock with the given ID does not exist.\nAdd new Stock");
                        //AddStock();
                        //return;
                    }

                    Console.Write("Enter quantity to buy: ");
                    if (!int.TryParse(Console.ReadLine(), out int quantityToBuy))
                    {
                        Console.WriteLine("Invalid quantity format.");
                        return;
                    }

                    if (quantityToBuy <= 0)
                    {
                        throw new NegativePriceOrQuantity("Quantity must be greater than zero.");
                    }

                    // Update quantity
                    stockToBuy.Quantity += quantityToBuy;

                    // Save to Stocks.txt
                    FileHandler.SaveStockToFile(stocks);
                    sqlOperations.UpdateStockQuantityinDB(stockToBuy.StockId, stockToBuy.Quantity);

                    // Log the trade
                    sqlOperations.InsertToTradeHistoryTable(1, stockToBuy, quantityToBuy);
                    trades.Add($"[BUY] StockId: {stockToBuy.StockId}, Name: {stockToBuy.Name}, Quantity Bought: {quantityToBuy}, Date: {DateTime.Now}");
                    FileHandler.SaveTradeToFile(trades);
                    Console.WriteLine("Stock purchase successful and logged.");
                }
                catch (InvalidStockID ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (NegativePriceOrQuantity ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected Error: " + ex.Message);
                }
            }
        }

        public static void SellStock()
        {
            try
            {
                Console.Write("Enter Stock ID to sell: ");
                if (!int.TryParse(Console.ReadLine(), out int stockId))
                {
                    Console.WriteLine("Invalid stock ID format.");
                    return;
                }

                Stock stockToSell = stocks.FirstOrDefault(s => s.StockId == stockId);
                if (stockToSell == null)
                {
                    throw new InvalidStockID("Stock with the given ID does not exist.");
                }

                Console.Write("Enter quantity to sell: ");
                if (!int.TryParse(Console.ReadLine(), out int quantityToSell))
                {
                    Console.WriteLine("Invalid quantity format.");
                    return;
                }

                if (quantityToSell <= 0)
                {
                    throw new NegativePriceOrQuantity("Quantity must be greater than zero.");
                }

                if (quantityToSell > stockToSell.Quantity)
                {
                    throw new SellingMoreThanAvailableQuantity("Cannot sell more than available quantity.");
                }

                // Reduce quantity
                stockToSell.Quantity -= quantityToSell;

                // Save updated stock list
                FileHandler.SaveStockToFile(stocks);
                sqlOperations.UpdateStockQuantityinDB(stockToSell.StockId, stockToSell.Quantity);

                // Log the trade

                sqlOperations.InsertToTradeHistoryTable(2, stockToSell, quantityToSell);

                trades.Add($"[SELL] StockId: {stockToSell.StockId}, Name: {stockToSell.Name}, Quantity Sold: {quantityToSell}, Date: {DateTime.Now}");
                FileHandler.SaveTradeToFile(trades);
                Console.WriteLine("Stock sold successfully and trade logged.");
            }
            catch (InvalidStockID ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (NegativePriceOrQuantity ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (SellingMoreThanAvailableQuantity ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
        }

        public static void UpdateStock()
        {
            try
            {
                Console.WriteLine("Enter ID of stock that has to be updates.");
                if (!int.TryParse(Console.ReadLine(), out int stockID))
                {
                    Console.WriteLine("Invalid ID format.");
                    return;
                }

                Stock stockToUpdate = stocks.FirstOrDefault(s => s.StockId == stockID);
                if (stockToUpdate == null)
                {
                    throw new InvalidStockID("Stock with the given ID does not exist.");
                }

                Console.WriteLine("Updating stock: " + stockToUpdate.DisplayDetails());
                Console.WriteLine("Leave blank to keep current value.");

                Console.Write("Enter new Name (" + stockToUpdate.Name + "): ");
                string newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    stockToUpdate.Name = newName;
                }

                Console.Write("Enter new Quantity (" + stockToUpdate.Quantity + "): ");
                string qtyInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(qtyInput))
                {
                    if (!int.TryParse(qtyInput, out int newQty) || newQty < 0)
                        throw new NegativePriceOrQuantity("Quantity must be a positive number.");
                    stockToUpdate.Quantity = newQty;
                }

                Console.Write("Enter new Price (" + stockToUpdate.Price + "): ");
                string priceInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(priceInput))
                {
                    if (!decimal.TryParse(priceInput, out decimal newPrice) || newPrice < 0)
                        throw new NegativePriceOrQuantity("Price must be a positive number.");
                    stockToUpdate.Price = newPrice;
                }

                //Updates on type(Equity or Bond)
                if (stockToUpdate is EquityStock equityStock)
                {
                    Console.Write("Enter new Exchange (" + equityStock.Exchange + "): ");
                    string newExchange = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newExchange))
                    {
                        equityStock.Exchange = newExchange;
                    }
                }
                else if (stockToUpdate is BondStock bondStock)
                {
                    Console.Write("Enter new Interest (" + bondStock.InterestRate + "): ");
                    string newInterestInput = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newInterestInput))
                    {
                        if (!double.TryParse(newInterestInput, out double newInterest) || newInterest < 0)
                            throw new NegativePriceOrQuantity("Interest must be a positive number.");
                        bondStock.InterestRate = newInterest;
                    }

                }
                FileHandler.SaveStockToFile(stocks);
                sqlOperations.UpdateStockInDB(stockToUpdate);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
        }

        public static void DeleteStock()
        {
            try
            {
                Console.Write("Enter Stock ID to delete: ");
                if (!int.TryParse(Console.ReadLine(), out int stockId))
                {
                    Console.WriteLine("Invalid stock ID format.");
                    return;
                }

                Stock stockToDelete = stocks.FirstOrDefault(s => s.StockId == stockId);
                if (stockToDelete == null)
                {
                    throw new InvalidStockID("Stock with the given ID does not exist.");
                }

                Console.WriteLine("Are you sure you want to delete this stock? (Y/N)");
                Console.WriteLine(stockToDelete.DisplayDetails());
                string confirmation = Console.ReadLine();

                if (confirmation.Equals("y"))
                {
                    stocks.Remove(stockToDelete);
                    sqlOperations.DeleteStockFromSQL(stockToDelete.StockId);
                    // Save updated stock list to file
                    FileHandler.SaveStockToFile(stocks);

                    // Log trade
                    trades.Add($"[DELETE] StockId: {stockToDelete.StockId}, Name: {stockToDelete.Name}, Deleted on: {DateTime.Now}");
                    FileHandler.SaveTradeToFile(trades);

                    Console.WriteLine("Stock deleted successfully and trade logged.");
                }
                else
                {
                    Console.WriteLine("Delete operation cancelled.");
                }
            }
            catch (InvalidStockID ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
        }


        public static void ReportGeneration()
        {
            Reports reports = new Reports();
            reports.GenerateReport();
        }
    }

    
}
