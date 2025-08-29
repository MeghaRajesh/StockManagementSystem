using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;
using Stock_Management_System.Service;
using Stock_Management_System.Models;
using Stock_Management_System.Utils;

namespace StockManagementTest.Tests
{
    public class UpdateStockTests : IDisposable
    {
        private readonly StringWriter _consoleOutput;


        public UpdateStockTests()
        {
            // Reset shared state BEFORE each test
            StockService.stocks = new List<Stock>();

            if (File.Exists(FileHandler.stockFile))
                File.WriteAllText(FileHandler.stockFile, string.Empty);

            if (File.Exists(FileHandler.tradeFile))
                File.WriteAllText(FileHandler.tradeFile, string.Empty);

            _consoleOutput = new StringWriter();
            Console.SetOut(_consoleOutput);
        }

        public void Dispose()
        {
            // Reset Console after each test
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            Console.SetIn(new StreamReader(Console.OpenStandardInput()));
        }

        [Fact]
        public void UpdateStock_WithValidInput_UpdatesStockCorrectly()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TestStock", 100, 50.0m, "Equity", "NYSE")
            };

            Console.SetIn(new StringReader($"1\nUpdatedStock\n150\n60.0\nNASDAQ"));

            StockService.UpdateStock();

            var updated = (EquityStock)StockService.stocks.First();
            Assert.Equal("UpdatedStock", updated.Name);
            Assert.Equal(150, updated.Quantity);
            Assert.Equal(60.0m, updated.Price);
            Assert.Equal("NASDAQ", updated.Exchange);
        }

        [Fact]
        public void UpdateStock_WithNonNumericId_PrintsError()
        {
            Console.SetIn(new StringReader("abc\n"));

            StockService.UpdateStock();

            string result = _consoleOutput.ToString();
            Assert.Contains("Invalid ID format.", result);
        }

        [Fact]
        public void UpdateStock_WithInvalidId_ShowsError()
        {
            StockService.stocks = new List<Stock>(); // No stock with ID 999

            Console.SetIn(new StringReader("999\n"));

            StockService.UpdateStock();

            string result = _consoleOutput.ToString();
            Assert.Contains("Stock with the given ID does not exist.", result);
        }

        [Fact]
        public void UpdateStock_WithNegativeQuantity_ShowsError()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TestStock", 100, 50.0m, "Equity", "NYSE")
            };

            Console.SetIn(new StringReader($"1\nTestStock\n-10\n60\nNASDAQ"));

            StockService.UpdateStock();

            string result = _consoleOutput.ToString();
            Assert.Contains("Quantity must be a positive number.", result);
        }

        [Fact]
        public void UpdateStock_WithBlankInputs_KeepsOriginalValues()
        {
            var original = new EquityStock(1, "KeepStock", 100, 55.5m, "Equity", "NYSE");
            StockService.stocks = new List<Stock> { original };

            Console.SetIn(new StringReader($"1\n \n \n \n "));

            StockService.UpdateStock();

            var updated = (EquityStock)StockService.stocks.First();
            Assert.Equal("KeepStock", updated.Name);
            Assert.Equal(100, updated.Quantity);
            Assert.Equal(55.5m, updated.Price);
            Assert.Equal("NYSE", updated.Exchange);
        }

        [Fact]
        public void UpdateStock_WithNegativePrice_ShowsError()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "Stock", 100, 50.0m, "Equity", "NYSE")
            };

            Console.SetIn(new StringReader($"1\nStock\n100\n-55\nNASDAQ"));

            StockService.UpdateStock();

            string result = _consoleOutput.ToString();
            Assert.Contains("Price must be a positive number.", result);
        }

        [Fact]
        public void UpdateStock_BondStockWithNegativeInterest_ShowsError()
        {
            StockService.stocks = new List<Stock>
            {
                new BondStock(2, "BondStock", 100, 1000m, "Bond", 5.0)
            };

            Console.SetIn(new StringReader($"2\nBondUpdated\n100\n1000\n-2"));

            StockService.UpdateStock();

            string result = _consoleOutput.ToString();
            Assert.Contains("Interest must be a positive number.", result);
        }
    }
}
