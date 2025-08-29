using Microsoft.Data.SqlClient;
using Stock_Management_System.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Utils
{
    public class SQLOperations
    {

        /*
         add your database links, do not delete, just comment others connection string
         */

        //tharun db link
        string connectionString = @"Data Source=1C67D606F047501\SQLEXPRESS;Initial Catalog=StockManagement;Integrated Security=True;Trust Server Certificate=True";

        //Jatin ds link
        //string connectionString = @"Data Source=748A0A112F585B0\SQLEXPRESS;Initial Catalog=testdb;Integrated Security=True;Trust Server Certificate=True";


        //Brice ds link
        //string connectionString = @"Data Source=E3690B5A375E503\SQLEXPRESS;Initial Catalog=StockManagement;Integrated Security=True;Trust Server Certificate=True";
        
        //Anek link
        //string connectionString = @"Data Source=49910B97724F574\SQLEXPRESS;Initial Catalog=Stockmanagement;Integrated Security=True;Trust Server Certificate=True";
        
        //Megha ds link
        //string connectionString = @"Data Source=F67C9ED8A06B524\SQLEXPRESS;Initial Catalog=StockManagement;Integrated Security=True;Trust Server Certificate=True";

        public void CreateTable()
        {     
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("Connected to SQL Server");

                    string query = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects 
                                   WHERE name='Stocks' AND xtype='U')
                    CREATE TABLE Stocks(
                        StockId INT PRIMARY KEY,
                        StockName VARCHAR(50),
                        Quantity INT,
                        Price DECIMAL(18,2),
                        StockType VARCHAR(20),
                        Exchange VARCHAR(20),
                        Interest FLOAT
                    );";

                    string tradeHistoryQuery = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects 
                                   WHERE name='TradeHistory' AND xtype='U')
                    CREATE TABLE TradeHistory (
                        TradeId INT IDENTITY(1,1) PRIMARY KEY,
                        StockId INT NOT NULL,
                        TradeType VARCHAR(20) NOT NULL,
                        StockName VARCHAR(50) NOT NULL,
                        Quantity VARCHAR(50) NOT NULL,
                        TradeDate DATETIME NOT NULL
                    );";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                        Console.WriteLine("Table check complete. 'Stocks' table created if it did not already exist.");
                    }

                    using (SqlCommand command = new SqlCommand(tradeHistoryQuery, connection))
                    {
                        command.ExecuteNonQuery();
                        Console.WriteLine("Table check complete. 'Trade History' table created if it did not already exist.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // select * from stocks
        public List<Stock> GetAllStocksFromDB()
        {
            List<Stock> dbStocks = new List<Stock>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // select all query
                string query = "SELECT StockID, StockName, Quantity, Price, Exchange, StockType, Interest FROM Stocks;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string stockType = reader["StockType"].ToString();

                            if (stockType == "Equity")
                            {
                                dbStocks.Add(new EquityStock()
                                {
                                    StockId = Convert.ToInt32(reader["StockID"]),
                                    Name = reader["StockName"].ToString(),
                                    Type = stockType,
                                    Quantity = Convert.ToInt32(reader["Quantity"]),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Exchange = reader["Exchange"].ToString()
                                });
                            }
                            else if (stockType == "Bond")
                            {
                                dbStocks.Add(new BondStock()
                                {
                                    StockId = Convert.ToInt32(reader["StockID"]),
                                    Name = reader["StockName"].ToString(),
                                    Type = stockType,
                                    Quantity = Convert.ToInt32(reader["Quantity"]),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    InterestRate = Convert.ToDouble(reader["Interest"])
                                });
                            }
                        }
                    }
                }
            }
            return dbStocks;
        }

        public List<TradeHistory> GetAllTradesFromDB()
        {
            List<TradeHistory> dbTrades = new List<TradeHistory>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // select all query
                string query = "SELECT TradeID, StockId, TradeType, StockName, Quantity, TradeDate from TradeHistory;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dbTrades.Add(new TradeHistory()
                                {
                                    StockId = Convert.ToInt32(reader["StockID"]),
                                    TradeType = reader["TradeType"].ToString(),
                                    StockName = reader["StockName"].ToString(),
                                    Quantity = reader["Quantity"].ToString(),
                                    TradeDate = DateTime.Parse(reader["TradeDate"].ToString())
                                });
                        }
                    }
                }
            }
            return dbTrades;
        }

        public void SQLAddition(Stock stock)
        {
           
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query;

                    

                    if (stock.Type == "Equity")
                    {
                        query = @"INSERT INTO Stocks
                                (StockId, StockName, Quantity, Price, StockType, Exchange)
                                VALUES (@StockId, @StockName, @Quantity, @Price, @StockType, @Exchange);";

                    }
                    else
                    {
                        BondStock cStock = (BondStock)stock;
                        query = @"INSERT INTO Stocks
                                (StockId, StockName, Quantity, Price, StockType,Interest)
                                VALUES (@StockId, @StockName, @Quantity, @Price, @StockType,@Interest);";

                    }


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use parameters for safety
                        command.Parameters.AddWithValue("@StockId", stock.StockId);
                        command.Parameters.AddWithValue("@StockName", stock.Name);
                        command.Parameters.AddWithValue("@Quantity", stock.Quantity);
                        command.Parameters.AddWithValue("@Price", stock.Price);
                        command.Parameters.AddWithValue("@StockType", stock.Type);
                        if (stock.Type == "Equity")
                        {
                            EquityStock cStock = (EquityStock)stock;
                            command.Parameters.AddWithValue("@Exchange", cStock.Exchange );
                            //command.Parameters.AddWithValue("@Interest", )
                        }
                        else
                        {
                            BondStock cStock = (BondStock)stock;
                            command.Parameters.AddWithValue("@Interest", cStock.InterestRate);
                        }

                        int rows = command.ExecuteNonQuery();
                        Console.WriteLine(rows > 0 ? "Stock inserted successfully!" : "Insert failed.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

            
        }
        // updates the stock. used in buy and sell functionality
        public  void UpdateStockQuantityinDB(int stockId, int quantity)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"update stocks 
                                    set quantity = @quantity 
                                    WHERE StockId = @StockId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameter to prevent SQL Injection
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@StockId", stockId);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"Stock with ID {stockId} Updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine($"No stock found with ID {stockId}.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        //Updates all properties of stock
        public void UpdateStockInDB(Stock stock)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query;

                    if (stock.Type == "Equity")
                    {
                        query = @"
                                UPDATE Stocks SET 
                                    StockName = @StockName,
                                    Quantity = @Quantity,
                                    Price = @Price,
                                    StockType = @StockType,
                                    Exchange = @Exchange,
                                    Interest = NULL
                                WHERE StockId = @StockId";
                    }
                    else
                    {
                        query = @"
                                UPDATE Stocks SET 
                                    StockName = @StockName,
                                    Quantity = @Quantity,
                                    Price = @Price,
                                    StockType = @StockType,
                                    Interest = @Interest,
                                    Exchange = NULL
                                WHERE StockId = @StockId";
                    }

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StockId", stock.StockId);
                        command.Parameters.AddWithValue("@StockName", stock.Name);
                        command.Parameters.AddWithValue("@Quantity", stock.Quantity);
                        command.Parameters.AddWithValue("@Price", stock.Price);
                        command.Parameters.AddWithValue("@StockType", stock.Type);

                        if (stock.Type == "Equity")
                        {
                            EquityStock equity = (EquityStock)stock;
                            command.Parameters.AddWithValue("@Exchange", equity.Exchange);
                        }
                        else
                        {
                            BondStock bond = (BondStock)stock;
                            command.Parameters.AddWithValue("@Interest", bond.InterestRate);
                        }

                        int rows = command.ExecuteNonQuery();
                        Console.WriteLine(rows > 0 ? "Stock updated successfully!" : "Update failed. Stock not found.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        public void DeleteStockFromSQL(int stockId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "DELETE FROM Stocks WHERE StockId = @StockId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameter to prevent SQL Injection
                        command.Parameters.AddWithValue("@StockId", stockId);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"Stock with ID {stockId} deleted successfully.");
                        }
                        else
                        {
                            Console.WriteLine($"No stock found with ID {stockId}.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        public void InsertToTradeHistoryTable(int option, Stock stock, int quantity)
        {
            string insertQueryForTradeHistory = @"
                        INSERT INTO TradeHistory (
                            StockId,
                            TradeType,
                            StockName,
                            Quantity,
                            TradeDate
                        )
                        VALUES (
                            @StockId,
                            @TradeType,
                            @StockName,
                            @Quantity,
                            @TradeDate
                        );";


            string TradeType;
            string QuantityChange;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(insertQueryForTradeHistory, connection))
                    {
                        if(option == 1)
                        {
                            TradeType = "[BUY]";
                            QuantityChange = $"Bought: {quantity}";
                        }
                        else
                        {
                            TradeType = "[SELL]";
                            QuantityChange = $"Sold: {quantity}";
                        }
                        command.Parameters.AddWithValue("@StockId", stock.StockId);
                        command.Parameters.AddWithValue("@TradeType", TradeType);
                        command.Parameters.AddWithValue("@StockName", stock.Name);
                        command.Parameters.AddWithValue("@Quantity", QuantityChange);
                        command.Parameters.AddWithValue("@TradeDate", DateTime.Now);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"Trade added.");
                        }
                        else
                        {
                            Console.WriteLine($"Something went wrong.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
