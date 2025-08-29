using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Models
{
    public class BondStock : Stock
    {
        public double InterestRate { get; set; }
        public BondStock(int stockId, string name, int quantity, decimal price,string type, double interestRate) : base(stockId, name, quantity, price,type)
        {
            InterestRate = interestRate;
        }
       public BondStock() : base() { }

        public override string DisplayDetails()
        {
            //base.DisplayDetails();
            //Console.WriteLine($", Interest: {InterestRate}");
            return base.DisplayDetails()+ $",Interest: {InterestRate}";
        }

        public override string DisplayDetailsInFormat()
        {
            return string.Format(
                "Stock ID: {0,-5}  Name: {1,-10}  Type: {2,-8}  Quantity: {3,-5}  Price: {4,10:N}  InterestRate: {5}%",
                StockId, Name, Type, Quantity, Price, InterestRate);
        }

        public override string Display()
        {
            return string.Format(
                "   {0,-5}           {1,-10}       {2,-8}           {3,-5}     {4,10:N}             {5,8:N}%",
                StockId, Name, Type, Quantity, Price, InterestRate);
        }
    }
}
