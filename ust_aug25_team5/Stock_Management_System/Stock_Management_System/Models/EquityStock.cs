using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Models
{
    public class EquityStock : Stock
    {
        public string Exchange { get; set; }

        public EquityStock(int stockId, string name, int quantity, decimal price, string type,string exchange) : base(stockId, name, quantity, price,type)
        {
            Exchange = exchange;
        }
        public EquityStock() : base() { }

        public override string DisplayDetails()
        {
            //base.DisplayDetails();
            //Console.WriteLine($", Exchange: {Exchange}");
            return base.DisplayDetails() + $",Exchange: {Exchange}";
        }
        public override string DisplayDetailsInFormat()
        {
            return string.Format(
                "Stock ID: {0,-5}  Name: {1,-10}  Type: {2,-8}  Quantity: {3,-5}  Price: {4,10:N}  Exchange    : {5}",
                StockId, Name, Type, Quantity, Price, Exchange);
        }

        public override string Display()
        {
            return string.Format(
                "   {0,-5}           {1,-10}       {2,-8}           {3,-5}     {4,10:N}             {5,2}%",
                StockId, Name, Type, Quantity, Price, Exchange);
        }
    }
}
