using System;

class Program
{
    static void Main()
    {
        // Book titles
        string book1 = "";
        string book2 = "";
        string book3 = "";
        string book4 = "";
        string book5 = "";

        // Checked-out flags
        bool checkedOut1 = false;
        bool checkedOut2 = false;
        bool checkedOut3 = false;
        bool checkedOut4 = false;
        bool checkedOut5 = false;

        // Borrow tracking (limit = 3)
        int borrowedCount = 0;

        Console.WriteLine("Enhanced Library Manager");

        while (true)
        {
            Console.WriteLine("\nChoose: add, remove, display, search, borrow, return, exit");
            Console.Write("> ");
            string input = Console.ReadLine()?.Trim().ToLower();

            if (input == "exit")
            {
                Console.WriteLine("Exiting program.");
                break;
            }

            // ADD BOOK
            else if (input == "add")
            {
                if (book1 == "" || book2 == "" || book3 == "" || book4 == "" || book5 == "")
                {
                    Console.WriteLine("Enter book title:");
                    string title = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(title))
                    {
                        Console.WriteLine("Invalid title.");
                        continue;
                    }

                    if (book1 == "") book1 = title;
                    else if (book2 == "") book2 = title;
                    else if (book3 == "") book3 = title;
                    else if (book4 == "") book4 = title;
                    else book5 = title;

                    Console.WriteLine($"Added \"{title}\".");
                }
                else
                {
                    Console.WriteLine("Library is full.");
                }
            }

            // SEARCH FEATURE (5 pts requirement)
            else if (input == "search")
            {
                Console.WriteLine("Enter book title to search:");
                string title = Console.ReadLine()?.Trim();

                if (string.Equals(book1, title, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(book2, title, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(book3, title, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(book4, title, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(book5, title, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Book is available in the library.");
                }
                else
                {
                    Console.WriteLine("Book is NOT in the collection.");
                }
            }

            // BORROW BOOK (Borrow limit + check-out flag)
            else if (input == "borrow")
            {
                if (borrowedCount >= 3)
                {
                    Console.WriteLine("Borrowing limit reached (3 books max).");
                    continue;
                }

                Console.WriteLine("Enter book title to borrow:");
                string title = Console.ReadLine()?.Trim();

                if (string.Equals(book1, title, StringComparison.OrdinalIgnoreCase) && !checkedOut1)
                {
                    checkedOut1 = true;
                    borrowedCount++;
                    Console.WriteLine("Book borrowed.");
                }
                else if (string.Equals(book2, title, StringComparison.OrdinalIgnoreCase) && !checkedOut2)
                {
                    checkedOut2 = true;
                    borrowedCount++;
                    Console.WriteLine("Book borrowed.");
                }
                else if (string.Equals(book3, title, StringComparison.OrdinalIgnoreCase) && !checkedOut3)
                {
                    checkedOut3 = true;
                    borrowedCount++;
                    Console.WriteLine("Book borrowed.");
                }
                else if (string.Equals(book4, title, StringComparison.OrdinalIgnoreCase) && !checkedOut4)
                {
                    checkedOut4 = true;
                    borrowedCount++;
                    Console.WriteLine("Book borrowed.");
                }
                else if (string.Equals(book5, title, StringComparison.OrdinalIgnoreCase) && !checkedOut5)
                {
                    checkedOut5 = true;
                    borrowedCount++;
                    Console.WriteLine("Book borrowed.");
                }
                else
                {
                    Console.WriteLine("Book unavailable or already checked out.");
                }
            }

            // RETURN BOOK (remove checked-out flag)
            else if (input == "return")
            {
                Console.WriteLine("Enter book title to return:");
                string title = Console.ReadLine()?.Trim();

                if (string.Equals(book1, title, StringComparison.OrdinalIgnoreCase) && checkedOut1)
                {
                    checkedOut1 = false;
                    borrowedCount--;
                    Console.WriteLine("Book returned.");
                }
                else if (string.Equals(book2, title, StringComparison.OrdinalIgnoreCase) && checkedOut2)
                {
                    checkedOut2 = false;
                    borrowedCount--;
                    Console.WriteLine("Book returned.");
                }
                else if (string.Equals(book3, title, StringComparison.OrdinalIgnoreCase) && checkedOut3)
                {
                    checkedOut3 = false;
                    borrowedCount--;
                    Console.WriteLine("Book returned.");
                }
                else if (string.Equals(book4, title, StringComparison.OrdinalIgnoreCase) && checkedOut4)
                {
                    checkedOut4 = false;
                    borrowedCount--;
                    Console.WriteLine("Book returned.");
                }
                else if (string.Equals(book5, title, StringComparison.OrdinalIgnoreCase) && checkedOut5)
                {
                    checkedOut5 = false;
                    borrowedCount--;
                    Console.WriteLine("Book returned.");
                }
                else
                {
                    Console.WriteLine("Book was not checked out.");
                }
            }

            // DISPLAY BOOKS
            else if (input == "display")
            {
                Console.WriteLine("Books in library:");
                if (book1 != "") Console.WriteLine($"- {book1} {(checkedOut1 ? "(Checked Out)" : "")}");
                if (book2 != "") Console.WriteLine($"- {book2} {(checkedOut2 ? "(Checked Out)" : "")}");
                if (book3 != "") Console.WriteLine($"- {book3} {(checkedOut3 ? "(Checked Out)" : "")}");
                if (book4 != "") Console.WriteLine($"- {book4} {(checkedOut4 ? "(Checked Out)" : "")}");
                if (book5 != "") Console.WriteLine($"- {book5} {(checkedOut5 ? "(Checked Out)" : "")}");
            }

            else
            {
                Console.WriteLine("Invalid command.");
            }
        }
    }
}