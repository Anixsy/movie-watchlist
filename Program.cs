using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Movie> movies = new List<Movie>();

        Console.WriteLine("🎬 Welcome to the Movie Watchlist!");

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== MOVIE WATCHLIST MENU ===");
            Console.WriteLine("1. Add a movie");
            Console.WriteLine("2. Show all movies");
            Console.WriteLine("3. Mark a movie as watched");
            Console.WriteLine("4. Show only unwatched movies");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter movie title: ");
                string title = Console.ReadLine();

                Console.Write("Enter genre: ");
                string genre = Console.ReadLine();

                Movie movie = new Movie(title, genre);
                movies.Add(movie);

                Console.WriteLine("✅ Movie added successfully!");
            }
            else if (choice == "2")
            {
                if (movies.Count == 0)
                {
                    Console.WriteLine("No movies yet. Add one first!");
                }
                else
                {
                    Console.WriteLine("--- YOUR MOVIES ---");

                    for (int i = 0; i < movies.Count; i++)
                    {
                        Console.Write($"{i + 1}. ");
                        movies[i].ShowInfo();
                    }
                }
            }
            else if (choice == "3")
            {
                if (movies.Count == 0)
                {
                    Console.WriteLine("No movies yet. Add one first!");
                }
                else
                {
                    Console.Write("Enter the movie number to mark as watched: ");

                    int movieNumber = int.Parse(Console.ReadLine());
                    int index = movieNumber - 1;

                    if (index >= 0 && index < movies.Count)
                    {
                        movies[index].MarkAsWatched();
                        Console.WriteLine("✅ Movie marked as watched!");
                    }
                    else
                    {
                        Console.WriteLine("❌ Invalid movie number!");
                    }
                }
            }
            else if (choice == "4")
            {
                if (movies.Count == 0)
                {
                    Console.WriteLine("No movies yet. Add one first!");
                }
                else
                {
                    Console.WriteLine("--- UNWATCHED MOVIES ---");

                    int unwatchedCount = 0;

                    for (int i = 0; i < movies.Count; i++)
                    {
                        if (!movies[i].IsWatched)
                        {
                            Console.Write($"{i + 1}. ");
                            movies[i].ShowInfo();
                            unwatchedCount++;
                        }
                    }

                    if (unwatchedCount == 0)
                    {
                        Console.WriteLine("All movies watched! 🎉");
                    }
                }
            }
            else if (choice == "5")
            {
                Console.WriteLine("Goodbye!");
                running = false;
            }
            else
            {
                Console.WriteLine("❌ Invalid option. Please try again.");
            }
        }
    }
}