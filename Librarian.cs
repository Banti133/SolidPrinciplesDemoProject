using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public class Librarian : IBorrowReturn, ISearchable, IManageInventory
    {
        public void BorrowBook(string bookId)
        {
            Console.WriteLine($"Librarian Borrow Book, BookId: {bookId}");
        }

        public void ReturnBook(string bookId)
        {
            Console.WriteLine($"Librarian Return Book, BookId: {bookId}");
        }

        public void SearchCatalog(string searchTerm)
        {
            Console.WriteLine($"Librarian Search Book, Search Catalog: {searchTerm}");
        }

        public void AddBook(Book book)
        {
            Console.WriteLine($"Librarian Add Book, {book}");
        }

        public void RemoveBook(string bookId)
        {
            Console.WriteLine($"Librarian Remove Book, BookId: {bookId}");
        }
    }
}
