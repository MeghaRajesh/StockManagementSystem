using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Utils
{
    internal class SellingMoreThanAvailableQuantity : Exception
    {
        public SellingMoreThanAvailableQuantity() { }

        public SellingMoreThanAvailableQuantity(string message) :base(message){ }

    }

    internal class InvalidStockID  : Exception
    {
        public InvalidStockID() { }

        public InvalidStockID(string message) : base(message) { }

    }

     
    internal class NegativePriceOrQuantity : Exception
    {
        public NegativePriceOrQuantity() { }

        public NegativePriceOrQuantity(string message) : base(message) { }

    }

}
