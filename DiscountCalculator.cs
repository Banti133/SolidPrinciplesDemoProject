using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public class DiscountCalculator
    {
        public double CalculateDiscount(double price, IDiscount dis)
        {
            return dis.CalculateDiscount(price);
        }
    }

}
