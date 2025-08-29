using Stock_Management_System.Models;
using Stock_Management_System.Service;
using Stock_Management_System.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
// Prevents parallel execution to avoid shared state issues

namespace StockManagementTest.Tests
{
    public class BuyFunctionalityTests : IDisposable
    {
        private readonly StringWriter _consoleOutput;

        public BuyFunctionalityTests()
        {
            // Clear in-memory data
            StockService.stocks = new List<Stock>();
            StockService.trades = new List<string>();

            // Clear files if they exist
            if (File.Exists(FileHandler.stockFile))
                File.WriteAllText(FileHandler.stockFile, string.Empty);

            if (File.Exists(FileHandler.tradeFile))
                File.WriteAllText(FileHandler.tradeFile, string.Empty);

            // Capture console output
            _consoleOutput = new StringWriter();
            Console.SetOut(_consoleOutput);
        }

        public void Dispose()
        {
            // Reset console I/O
            Console.SetIn(new StreamReader(Console.OpenStandardInput()));
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
        }

        [Fact]
        public void BuyStock_WithValidIdAndQuantity_UpdatesQuantity()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(101, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("101\n5\n");
            Console.SetIn(input);

            StockService.BuyStock();

            Assert.Equal(15, StockService.stocks[0].Quantity);
            Assert.Contains("Stock purchase successful", _consoleOutput.ToString());
        }

        [Fact]
        public void BuyStock_WithInvalidIdFormat_ShowsError()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("abc\n");
            Console.SetIn(input);

            StockService.BuyStock();

            Assert.Contains("Invalid stock ID format", _consoleOutput.ToString());
        }

        [Fact]
        public void BuyStock_WithInvalidQuantityFormat_ShowsError()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("1\nfive\n");
            Console.SetIn(input);

            StockService.BuyStock();

            Assert.Contains("Invalid quantity format", _consoleOutput.ToString());
        }

        [Fact]
        public void BuyStock_WithNonExistentId_ThrowsInvalidStockId()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("99\n");
            Console.SetIn(input);

            StockService.BuyStock();

            Assert.Contains("Error: Stock with the given ID does not exist", _consoleOutput.ToString());
        }

        [Fact]
        public void BuyStock_WithNegativeQuantity_ThrowsException()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("1\n-5\n");
            Console.SetIn(input);

            StockService.BuyStock();

            Assert.Contains("Error: Quantity must be greater than zero", _consoleOutput.ToString());
        }

        [Fact]
        public void BuyStock_WithEmptyStockList_CallsAddStock()
        {
            StockService.stocks = new List<Stock>();

            var input = new StringReader(""); // no further input needed
            Console.SetIn(input);

            StockService.BuyStock();

            Assert.Contains("your stocks are empty!", _consoleOutput.ToString());
        }
    }
}
