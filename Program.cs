using System;

class Program
{
    static void Main()
    {
        // Declare five string variables to store book titles. Initialize as empty strings.
        string book1 = "";
        string book2 = "";
        string book3 = "";
        string book4 = "";
        string book5 = "";

        // Main program header
        Console.WriteLine("Simple Library Manager");

        // Main loop: continuously prompt the user for actions until "exit" is entered.
        while (true)
        {
            Console.WriteLine("\nChoose an action: add, remove, display, exit");
            Console.Write("> ");
            string input = Console.ReadLine();
            if (input == null)
            {
                // Defensive check: if ReadLine returns null, restart prompt
                continue;
            }

            string action = input.Trim().ToLower();

            // Exit command
            if (action == "exit")
            {
                Console.WriteLine("Exiting program.");
                break;
            }

            // ADD a book
            else if (action == "add")
            {
                // Only allow adding if at least one book variable is empty
                if (book1 == "" || book2 == "" || book3 == "" || book4 == "" || book5 == "")
                {
                    Console.WriteLine("Enter book title to add:");
                    string title = Console.ReadLine();
                    if (title == null)
                    {
                        Console.WriteLine("Invalid input. Title not added.");
                        continue;
                    }
                    title = title.Trim();
                    if (title == "")
                    {
                        Console.WriteLine("Title cannot be empty.");
                        continue;
                    }

                    // Store in the first available empty variable
                    if (book1 == "")
                    {
                        book1 = title;
                        Console.WriteLine($"Added \"{title}\".");
                    }
                    else if (book2 == "")
                    {
                        book2 = title;
                        Console.WriteLine($"Added \"{title}\".");
                    }
                    else if (book3 == "")
                    {
                        book3 = title;
                        Console.WriteLine($"Added \"{title}\".");
                    }
                    else if (book4 == "")
                    {
                        book4 = title;
                        Console.WriteLine($"Added \"{title}\".");
                    }
                    else // book5 must be empty here
                    {
                        book5 = title;
                        Console.WriteLine($"Added \"{title}\".");
                    }
                }
                else
                {
                    Console.WriteLine("Library is full. Cannot add more books.");
                }
            }

            // REMOVE a book
            else if (action == "remove")
            {
                // Only allow removing if at least one book exists
                if (book1 == "" && book2 == "" && book3 == "" && book4 == "" && book5 == "")
                {
                    Console.WriteLine("Library is empty. Nothing to remove.");
                    continue;
                }

                Console.WriteLine("Enter the title of the book to remove:");
                string title = Console.ReadLine();
                if (title == null)
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }
                title = title.Trim();
                if (title == "")
                {
                    Console.WriteLine("Title cannot be empty.");
                    continue;
                }

                // Search for a match (case-insensitive). If found, clear that variable.
                if (string.Equals(book1, title, StringComparison.OrdinalIgnoreCase))
                {
                    book1 = "";
                    Console.WriteLine($"Removed \"{title}\".");
                }
                else if (string.Equals(book2, title, StringComparison.OrdinalIgnoreCase))
                {
                    book2 = "";
                    Console.WriteLine($"Removed \"{title}\".");
                }
                else if (string.Equals(book3, title, StringComparison.OrdinalIgnoreCase))
                {
                    book3 = "";
                    Console.WriteLine($"Removed \"{title}\".");
                }
                else if (string.Equals(book4, title, StringComparison.OrdinalIgnoreCase))
                {
                    book4 = "";
                    Console.WriteLine($"Removed \"{title}\".");
                }
                else if (string.Equals(book5, title, StringComparison.OrdinalIgnoreCase))
                {
                    book5 = "";
                    Console.WriteLine($"Removed \"{title}\".");
                }
                else
                {
                    Console.WriteLine("Book not found in the library.");
                }
            }

            // DISPLAY books
            else if (action == "display")
            {
                // Print only the non-empty book variables
                if (book1 == "" && book2 == "" && book3 == "" && book4 == "" && book5 == "")
                {
                    Console.WriteLine("Library is empty.");
                }
                else
                {
                    Console.WriteLine("Books in library:");
                    if (book1 != "") Console.WriteLine("- " + book1);
                    if (book2 != "") Console.WriteLine("- " + book2);
                    if (book3 != "") Console.WriteLine("- " + book3);
                    if (book4 != "") Console.WriteLine("- " + book4);
                    if (book5 != "") Console.WriteLine("- " + book5);
                }
            }

            // Handle invalid commands
            else
            {
                Console.WriteLine("Invalid command. Please enter: add, remove, display, or exit.");
            }
        }
    }
}
