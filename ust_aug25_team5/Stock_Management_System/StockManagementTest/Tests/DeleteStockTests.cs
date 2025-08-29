using Stock_Management_System.Models;
using Stock_Management_System.Service;
using Stock_Management_System.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;


namespace StockManagementTest.Tests
{
    public class DeleteStockTests : IDisposable
    {
        private readonly StringWriter _consoleOutput;

        public DeleteStockTests()
        {
            // Reset state before each test
            StockService.stocks = new List<Stock>();
            StockService.trades = new List<string>();

            // Clear stock and trade files before each test
            if (File.Exists(FileHandler.stockFile))
                File.WriteAllText(FileHandler.stockFile, string.Empty);

            if (File.Exists(FileHandler.tradeFile))
                File.WriteAllText(FileHandler.tradeFile, string.Empty);

            // Setup console output capture
            _consoleOutput = new StringWriter();
            Console.SetOut(_consoleOutput);
        }

        public void Dispose()
        {
            // Restore console IO
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            Console.SetIn(new StreamReader(Console.OpenStandardInput()));
        }

        [Fact]
        public void DeleteStock_WithInvalidIdFormat_ShowsError()
        {
            var input = new StringReader("abc\n"); // non-numeric input
            Console.SetIn(input);

            StockService.DeleteStock();

            Assert.Contains("Invalid stock ID format.", _consoleOutput.ToString());
        }

        [Fact]
        public void DeleteStock_WithNonExistingId_ShowsError()
        {
            var input = new StringReader("99\n"); // stockId not found
            Console.SetIn(input);

            StockService.DeleteStock();

            Assert.Contains("Stock with the given ID does not exist.", _consoleOutput.ToString());
        }

        [Fact]
        public void DeleteStock_WithExistingIdAndConfirmYes_DeletesStock()
        {
            var stock = new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE");
            StockService.stocks = new List<Stock> { stock };
            StockService.trades = new List<string>();

            var input = new StringReader("1\ny\n"); // stockId = 1, confirm yes
            Console.SetIn(input);

            StockService.DeleteStock();

            Assert.Empty(StockService.stocks);           // stock removed
            Assert.Single(StockService.trades);          // trade logged
            Assert.Contains("Stock deleted successfully", _consoleOutput.ToString());
        }

        [Fact]
        public void DeleteStock_WithExistingIdAndConfirmNo_DoesNotDelete()
        {
            var stock = new EquityStock(1, "Infosys", 15, 800, "Equity", "BSE");
            StockService.stocks = new List<Stock> { stock };
            StockService.trades = new List<string>();

            var input = new StringReader("1\nn\n"); // stockId = 1, confirm no
            Console.SetIn(input);

            StockService.DeleteStock();

            Assert.Single(StockService.stocks); // stock remains
            Assert.Empty(StockService.trades);  // no trade logged
            Assert.Contains("Delete operation cancelled.", _consoleOutput.ToString());
        }
    }
}
