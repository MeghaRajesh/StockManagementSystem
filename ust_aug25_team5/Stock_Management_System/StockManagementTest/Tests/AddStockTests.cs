using Stock_Management_System.Models;
using Stock_Management_System.Service;
using Stock_Management_System.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)] // Disable parallel tests globally in this assembly

namespace StockManagementTest.Tests
{

    public class AddStockTests : IDisposable
    {
        private readonly StringWriter _consoleOutput;

        public AddStockTests()
        {
            // Reset static state before each test
            StockService.stocks = new List<Stock>();

            // Clear stock and trade files before each test (adjust paths if needed)
            if (File.Exists(FileHandler.stockFile))
                File.WriteAllText(FileHandler.stockFile, string.Empty);

            if (File.Exists(FileHandler.tradeFile))
                File.WriteAllText(FileHandler.tradeFile, string.Empty);

            // Setup Console output capture
            _consoleOutput = new StringWriter();
            Console.SetOut(_consoleOutput);
        }

        public void Dispose()
        {
            // Restore Console input/output after each test
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            Console.SetIn(new StreamReader(Console.OpenStandardInput()));
        }

        [Fact]
        public void AddStock_WithValidEquity_AddsStock()
        {
            var input = new StringReader("e\n1\nTCS\n10\n1000\nNSE\n");
            Console.SetIn(input);

            var stock = StockService.AddStock();

            Assert.NotNull(stock);
            Assert.IsType<EquityStock>(stock);
            Assert.Contains("Stock added to File successfully!", _consoleOutput.ToString());
        }

        [Fact]
        public void AddStock_WithNegativeId_ShowsError()
        {
            var input = new StringReader("e\n-1\nTCS\n10\n1000\nNSE\n");
            Console.SetIn(input);

            var stock = StockService.AddStock();

            Assert.Null(stock);
            Assert.Contains("Stock Id cannot be negative.", _consoleOutput.ToString());
        }

        [Fact]
        public void AddStock_WithNullName_ShowsError()
        {
            var input = new StringReader("e\n10\n\n5\n100\nNSE\n");
            Console.SetIn(input);

            var stock = StockService.AddStock();

            Assert.Null(stock);
            Assert.Contains("Name cannot be empty.", _consoleOutput.ToString());
        }

        [Fact]
        public void AddStock_WithValidBond_AddsStock()
        {
            var input = new StringReader("b\n2\nGovBond\n20\n500\n5.5\n");
            Console.SetIn(input);

            var stock = StockService.AddStock();

            Assert.NotNull(stock);
            Assert.IsType<BondStock>(stock);
            Assert.Contains("Stock added to File successfully!", _consoleOutput.ToString());
        }

        [Fact]
        public void AddStock_WithInvalidType_ShowsError()
        {
            var input = new StringReader("x\n");
            Console.SetIn(input);

            var stock = StockService.AddStock();

            Assert.Null(stock);
            Assert.Contains("Type must be e for Equity or b for Bond.", _consoleOutput.ToString());
        }

        [Fact]
        public void AddStock_WithExistingId_ShowsError()
        {
            // Add a stock with ID = 1 initially
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "Infosys", 5, 500, "Equity", "BSE")
            };

            var input = new StringReader("e\n1\nTCS\n10\n1000\nNSE\n");
            Console.SetIn(input);

            var stock = StockService.AddStock();

            Assert.Null(stock);
            Assert.Contains("Stock with ID 1 already exists.", _consoleOutput.ToString());
            Assert.Single(StockService.stocks);
        }
    }
}
