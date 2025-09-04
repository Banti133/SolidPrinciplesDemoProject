using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public class Vehicle
    {
        public virtual void StartEngine()
        {
            Console.WriteLine("Starting generic vehicle engine.");
        }
    }
}
