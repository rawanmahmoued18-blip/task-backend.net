using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            library myLibrary = new library();
            Librarian librarian = new Librarian();
            user user1 = new user();

            Console.Write("Enter your name: ");
            user1.name = Console.ReadLine();

            Console.Write("Enter your library card number: ");
            libraryCard card = new libraryCard();
            card.cardNum = Console.ReadLine();
            user1.libcard = card;


            Console.Write("\nEnter number of books: ");
            int numberOfBooks = int.Parse(Console.ReadLine());

            for (int i = 0; i < numberOfBooks; i++)
            {
                Book book = new Book();

                Console.Write($"\nEnter title of book {i + 1}: ");
                book.title = Console.ReadLine();

                Console.Write($"Enter author of book {i + 1}: ");
                book.auther = Console.ReadLine();

                librarian.Addbook(book, myLibrary);
            }


            Console.WriteLine("\n===== Books in Library =====");
            librarian.display(myLibrary);

            while (true)
            {
                Console.Write("\nEnter the title of the book you want to borrow: ");
                string title = Console.ReadLine();

                Book bookToBorrow = myLibrary.FindBook(title);

                if (bookToBorrow != null)
                {
                    user1.Borrwbook(title, myLibrary);
                    break;
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }
            }

            Console.Write("\nDo you want to remove a book? (yes/no): ");
            string answer = Console.ReadLine();

            if (answer.ToLower() == "yes")
            {
                Console.Write("Enter the title of the book you want to remove: ");
                string removeTitle = Console.ReadLine();

                Book bookToRemove = myLibrary.FindBook(removeTitle);

                if (bookToRemove != null)
                {
                    librarian.Removebook(bookToRemove, myLibrary);

                    Console.WriteLine("\nBook removed successfully!");

                    Console.WriteLine("\n Books in Library After Removing ");
                    librarian.display(myLibrary);
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }
            }
            else
            {
                Console.WriteLine("No book will be removed.");
            }
        }
        public class libraryCard
        {
            public string cardNum { get; set; }
        }
        public class Book
        {
            public string title { get; set; }
            public string auther { get; set; }
        }
        public class user
        {
            public string name { get; set; }
            public libraryCard libcard { get; set; }

            public void Borrwbook(string title,library library)
            {
                Book book = library.FindBook(title);

                if (book != null)
                {
                    Console.WriteLine("Book borrowed successfully");
                }
                else
                {
                    Console.WriteLine("Book not found");
                }
            }
        }
        public class Librarian
        {
            public void Addbook(Book book, library library)
            {
                library.books.Add(book);
            }
            public void Removebook(Book book, library library)
            {
                library.books.Remove(book);
            }
            public void display(library library)
            {
                foreach (Book book in library.books)
                {
                    Console.WriteLine(book.title);
                }
            }
        }
            public class library
            {
                public List<Book> books { get; set; }
                public library()
                {
                    books = new List<Book>();
                }
                public Book FindBook(string title)
                {
                    foreach (Book book in books)
                    {
                        if (book.title == title)
                        {
                            return book;
                        }
                    }

                    return null;
                }
            }
        }
    }
