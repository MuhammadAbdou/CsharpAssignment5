using System;

namespace Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            // ---------- Q01 ----------
            {
                Console.WriteLine("--- Q01 ---");
                // Console.WriteLine(book.password);
                // COMPILE-TIME ERROR (CS0122): 'Book.password' is inaccessible due to its protection level.
                // Why? "private" members can be used ONLY inside the class that declares them (Book).
                // Main is in another class, so it cannot see the field.
                // The class can still expose it in a controlled way, for example with a method:
                Console.WriteLine(book.CheckPassword("secret")); // True
            }

            // ---------- Q02 ----------
            {
                Console.WriteLine("--- Q02 ---");
                Console.WriteLine(book.copiesInStock); // 5
                // YES, it compiles. "internal" means accessible from anywhere inside the SAME ASSEMBLY
                // (the same project). Book and Main are in the same project, so Main can use it.
                // Code from another project could not access it.
            }

            // ---------- Q03 ----------
            {
                Console.WriteLine("--- Q03 ---");
                book.Title = "Clean Code";
                Console.WriteLine(book.Title);
            }

            // ---------- Q04 ----------
            {
                Console.WriteLine("--- Q04 ---");
                book.Genre = Genre.Science;
                Console.WriteLine(book.Genre); // Science
            }

            // ---------- Q05 ----------
            {
                Console.WriteLine("--- Q05 ---");
                Console.WriteLine((int)Genre.Fiction);    // 0
                Console.WriteLine((int)Genre.NonFiction); // 1
                Console.WriteLine((int)Genre.Science);    // 2
            }

            // ---------- Q06 ----------
            {
                Console.WriteLine("--- Q06 ---");
                int genreNumber = 1;
                Genre genreFromNumber = (Genre)genreNumber;
                Console.WriteLine(genreFromNumber); // NonFiction
            }

            // ---------- Q07 ----------
            {
                Console.WriteLine("--- Q07 ---");
                Genre genre = Genre.Fiction;
                string genreString = genre.ToString();
                Console.WriteLine(genreString); // Fiction
            }

            // ---------- Q08 ----------
            {
                Console.WriteLine("--- Q08 ---");
                string genreText = "Science";
                Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
                Console.WriteLine(parsedGenre); // Science
            }

            // ---------- Q09 ----------
            {
                Console.WriteLine("--- Q09 ---");
                string genreText = "Mystery";
                if (Enum.TryParse(genreText, out Genre result))
                {
                    Console.WriteLine(result);
                }
                else
                {
                    Console.WriteLine("Unknown genre"); // "Mystery" is not a Genre value
                }
            }
        }
    }

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    class Book
    {
        // Q01: private, visible only inside Book
        private string password = "secret";

        // Q02: internal, visible inside the whole project (assembly)
        internal int copiesInStock = 5;

        // Q03: public, visible everywhere
        public string Title = "";

        // Q04: Genre property
        public Genre Genre { get; set; }

        public bool CheckPassword(string input)
        {
            return input == password;
        }
    }
}