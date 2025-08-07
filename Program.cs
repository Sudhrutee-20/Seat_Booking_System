using System;
using System.Collections.Generic;

namespace Seat_Booking_System
    {
        class Program
        {
            // Step 1: Declare constants for rows and columns
            const int Rows = 50;
            const int Columns = 10;

            // Step 2: Initialize 2D array for seating (false = available, true = booked)
            static bool[,] seats = new bool[Rows, Columns];

            static void Main(string[] args)
            {
                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n--- Theatre Seat Booking System ---");
                    Console.WriteLine("1. Display Seating Arrangement");
                    Console.WriteLine("2. Book a Seat");
                    Console.WriteLine("3. Exit");
                    Console.Write("Choose an option (1-3): ");

                    string input = Console.ReadLine();

                    switch (input)
                    {
                        case "1":
                            DisplaySeats();
                            break;
                        case "2":
                            BookSeat();
                            break;
                        case "3":
                            running = false;
                            Console.WriteLine("Exiting system. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
            }

            // Step 3: Display the seating arrangement
            static void DisplaySeats()
            {
                Console.WriteLine("\nSeating Arrangement (O = Available, X = Booked):");
                for (int i = 0; i < Rows; i++)
                {
                    Console.Write($"Row {i + 1,2}: ");
                    for (int j = 0; j < Columns; j++)
                    {
                        Console.Write(seats[i, j] ? "X " : "O ");
                    }
                    Console.WriteLine();
                }
            }

            // Step 4: Allow user to book a seat
            static void BookSeat()
            {
                Console.Write("Enter Row Number (1-50): ");
                if (!int.TryParse(Console.ReadLine(), out int row) || row < 1 || row > Rows)
                {
                    Console.WriteLine("Invalid row number.");
                    return;
                }

                Console.Write("Enter Column Number (1-10): ");
                if (!int.TryParse(Console.ReadLine(), out int col) || col < 1 || col > Columns)
                {
                    Console.WriteLine("Invalid column number.");
                    return;
                }

                // Adjust for 0-based indexing
                row -= 1;
                col -= 1;

                // Step 5: Check and book the seat
                if (seats[row, col])
                {
                    Console.WriteLine("That seat is already booked.");
                }
                else
                {
                    seats[row, col] = true;
                    Console.WriteLine($"Seat at Row {row + 1}, Column {col + 1} has been booked.");
                }
            }
        }
    }

