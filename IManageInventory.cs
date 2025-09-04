using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public interface IManageInventory
    {
        void AddBook(Book book);
        void RemoveBook(string bookId);
    }
}
