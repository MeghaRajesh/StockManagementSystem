using Stock_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Utils
{
    internal class StockIdComparer : IEqualityComparer<Stock>
    {
        public bool Equals(Stock x, Stock y)
        {
            if (x == null || y == null)
                return false;

            return x.StockId == y.StockId;
        }

        public int GetHashCode(Stock obj)
        {
            return obj.StockId.GetHashCode();
        }
    }
}
