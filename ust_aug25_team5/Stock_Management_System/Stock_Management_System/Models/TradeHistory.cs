using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Models
{
    public class TradeHistory
    {
        public int StockId { get; set; }
        public string TradeType { get; set; }
        public string StockName { get; set; }
        public string Quantity { get; set; }
        public DateTime TradeDate { get; set; }

        public TradeHistory(int stockId, 
            string stockName, 
            string tradeType,
            string quantity,
            DateTime tradeDate 
            )
        {
            StockId = stockId;
            TradeType = tradeType;
            StockName = stockName;
            Quantity = quantity;
            TradeDate = tradeDate;
        }

        public TradeHistory()
        {
        }



        public string Display()
        {
            return string.Format(
                "   {0,-5}           {1,-10}       {2,-8}       {3,-5}           {4,-20}",
                StockId, TradeType, StockName, Quantity, TradeDate);
        }
    }



}
