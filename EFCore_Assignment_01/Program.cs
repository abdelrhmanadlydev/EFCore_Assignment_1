
using EFCore_Assignment_01.AirLine;
using EFCore_Assignment_01.iti;
using Microsoft.EntityFrameworkCore;
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Starting Code First Airline System...");

        using AirlineContext airlineContext = new AirlineContext();
        {
            // Ensure database created
        }

        using ITIContext itiContext = new ITIContext();
        {
            // Ensure database created
        }
       
    }
}
