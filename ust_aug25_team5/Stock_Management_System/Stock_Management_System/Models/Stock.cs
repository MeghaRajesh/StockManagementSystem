using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Models
{
    public abstract class Stock
    {
        public int StockId { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public string Type { get; set; }

        public Stock() { }
        public Stock(int stockId, string name, int quantity, decimal price,string type)
        {
            //if (stockId < 0) throw new ArgumentException("Stock Id cannot be negative.");
            //if (name.Trim().Equals("")) throw new ArgumentException("Name cannot be empty.");
            //if (quantity < 0) throw new ArgumentException("Quantity cannot be less than 0.");
            //if (price <= 0) throw new ArgumentException("Quantity cannot be less than or equal to 0.");

            StockId = stockId;
            Name = name;
            Quantity = quantity;
            Price = price;
            Type = type;
        }


        public virtual string DisplayDetails()
        {
            //Console.WriteLine($"Stock Details:\nStockId: {StockId}, Name: {Name},Type:{Type} Quantity: {Quantity}, Price: {Price}");
            return $"StockId: {StockId},Name: {Name},Type:{Type},Quantity: {Quantity},Price: {Price}";        
        }

        public virtual string DisplayDetailsInFormat() { return ""; }
        public virtual string Display()
        {
            return "";
        }
    }
}
