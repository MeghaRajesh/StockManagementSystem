using Stock_Management_System.Models;
using Stock_Management_System.Service;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Stock_Management_System.Utils
{
    internal class Reports
    {
        public static SQLOperations sqlOperations = new SQLOperations();

        private List<Stock> stocks = sqlOperations.GetAllStocksFromDB();

        private List<TradeHistory> trades = sqlOperations.GetAllTradesFromDB();
        public void TotalInventoryValue()
        {
            decimal totalInventoryValue = stocks.Sum(stock => stock.Quantity * stock.Price);
            Console.WriteLine("\nTotal Inventory Value");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Total Value: ${totalInventoryValue:N2}");
        }

        public void MostExpensiveStock()
        {
            Stock stock = stocks.OrderByDescending(s => s.Price).FirstOrDefault();
            Console.WriteLine("\nMost Expensive Stock");
            Console.WriteLine("----------------------------------------");
            if (stock != null)
                Console.WriteLine(stock.DisplayDetailsInFormat());
            else
                Console.WriteLine("No stock data available.");
        }

        public void LowestQuantityStock()
        {
            Stock stock = stocks.OrderBy(s => s.Quantity).FirstOrDefault();
            Console.WriteLine("\nLowest Quantity Stock");
            Console.WriteLine("----------------------------------------");
            if (stock != null)
                Console.WriteLine(stock.DisplayDetailsInFormat());
            else
                Console.WriteLine("No stock data available.");
        }

        public void AverageStockPrice()
        {
            Console.WriteLine("\nAverage Stock Price");
            Console.WriteLine("----------------------------------------");
            if (stocks.Count > 0)
            {
                decimal avgPrice = stocks.Average(stock => stock.Price);
                Console.WriteLine($"Average Price: ${avgPrice:N2}");
            }
            else
            {
                Console.WriteLine("No stock data available.");
            }
        }

        public void StockListReport()
        {
            List<EquityStock> equityStocks = new List<EquityStock>();
            List<BondStock> bondStocks = new List<BondStock>();

            Console.WriteLine("\nStock List");
            Console.WriteLine("-------------------------------------------------------------------------------------------------");
            foreach (Stock item in stocks)
            {
                if(item is EquityStock)
                {
                    EquityStock equityStock = (EquityStock)item;
                    equityStocks.Add(equityStock);
                }
                else
                {
                    BondStock bondStock = (BondStock)item;
                    bondStocks.Add(bondStock);
                }
            }

            Console.WriteLine("\nEquity Stocks:");
            Console.WriteLine("-------------------------------------------------------------------------------------------------");
            Console.WriteLine($"{"ID",+5} {"Name",+17} {"Type",+17} {"Qty",15} {"Price(in $)",+22} {"Exchange",+15}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------");
            foreach (EquityStock item in equityStocks)
            {
                Console.WriteLine(item.Display());
            }

            Console.WriteLine("\n");

            Console.WriteLine("\nBond Stocks:");
            Console.WriteLine("-------------------------------------------------------------------------------------------------");
            Console.WriteLine($"{"ID",+5} {"Name",+17} {"Type",+17} {"Qty",15} {"Price(in $)",+18} {"Interest Rate",+20}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------");
            foreach (BondStock item in bondStocks)
            {
                Console.WriteLine(item.Display());
            }


        }


        public void TradeHistoryReport()
        {
            Console.WriteLine("\nTrade History");
            Console.WriteLine("---------------------------------------------------------------------------------------------");
            Console.WriteLine($"{"Stock ID",+5} {"Trade Type",+17} {"Stock Name",+17} {"Quantity",15} {"Date",+22}");
            Console.WriteLine("---------------------------------------------------------------------------------------------");

            foreach (TradeHistory item in trades)
            {
                Console.WriteLine(item.Display());
            }
        }

        public void GenerateReport()
        {
            Console.WriteLine("\n===================== INVENTORY REPORT ========================================================");
            TotalInventoryValue();
            MostExpensiveStock();
            LowestQuantityStock();
            AverageStockPrice();
            StockListReport();
            TradeHistoryReport();
            Console.WriteLine("=================================================================================================\n");
        }
    }
}
