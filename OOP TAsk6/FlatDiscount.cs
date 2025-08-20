using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_TAsk6
{
    internal class FlatDiscount : Discount

    {

        private decimal flatAmount;

        public FlatDiscount(decimal amount)
        {
            flatAmount = amount;
            Name = "Flat Discount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            if (quantity > 0)
                return flatAmount;
            else
                return 0;
        }
    }
}
