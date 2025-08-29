using Stock_Management_System.Models;
using Stock_Management_System.Service;
using Stock_Management_System.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;



namespace StockManagementTest.Tests
{
    public class SellStockTests : IDisposable
    {
        private readonly StringWriter _consoleOutput;

        public SellStockTests()
        {
            // Reset in-memory stock/trade data
            StockService.stocks = new List<Stock>();
            StockService.trades = new List<string>();

            // Clear persistent file data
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
        public void SellStock_WithValidIdAndQuantity_UpdatesQuantity()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            Console.SetIn(new StringReader("1\n5\n"));
            StockService.SellStock();

            Assert.Equal(5, StockService.stocks[0].Quantity);
            Assert.Contains("Stock sold successfully", _consoleOutput.ToString());
        }

        [Fact]
        public void SellStock_WithInvalidIdFormat_ShowsError()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            Console.SetIn(new StringReader("abc\n"));
            StockService.SellStock();

            Assert.Contains("Invalid stock ID format", _consoleOutput.ToString());
        }

        [Fact]
        public void SellStock_WithInvalidQuantityFormat_ShowsError()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            Console.SetIn(new StringReader("1\nten\n"));
            StockService.SellStock();

            Assert.Contains("Invalid quantity format", _consoleOutput.ToString());
        }

        [Fact]
        public void SellStock_WithNonExistentId_ThrowsInvalidStockId()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            Console.SetIn(new StringReader("99\n"));
            StockService.SellStock();

            Assert.Contains("Error: Stock with the given ID does not exist", _consoleOutput.ToString());
        }

        [Fact]
        public void SellStock_WithNegativeQuantity_ThrowsException()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            Console.SetIn(new StringReader("1\n-3\n"));
            StockService.SellStock();

            Assert.Contains("Error: Quantity must be greater than zero", _consoleOutput.ToString());
        }

        [Fact]
        public void SellStock_WithQuantityMoreThanAvailable_ThrowsException()
        {
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 5, 1000, "Equity", "NSE")
            };

            Console.SetIn(new StringReader("1\n10\n"));
            StockService.SellStock();

            Assert.Contains("Error: Cannot sell more than available quantity", _consoleOutput.ToString());
        }
    }
}
