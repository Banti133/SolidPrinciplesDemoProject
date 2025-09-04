using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public class Guest : ISearchable
    {
        public void SearchCatalog(string searchTerm)
        {
            Console.WriteLine($"Guest Search Book, Search Catalog: {searchTerm}");
        }
    }
}
