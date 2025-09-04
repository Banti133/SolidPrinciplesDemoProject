using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public interface IDiscount
    {
        double CalculateDiscount(double price);
    }
}
