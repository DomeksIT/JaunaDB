using System;
using System.Linq;                     
using CarConsoleApp;
using CarConsoleApp.Models;
using Microsoft.EntityFrameworkCore;


Console.WriteLine("=== Car Console App ===");

using (var db = new CarDbContext())
{
    db.Database.EnsureCreated();

    bool running = true;
    while (running)
    {
        Console.WriteLine("\nIzvēlies darbību:");
        Console.WriteLine("1 - Pievienot īpašnieku");
        Console.WriteLine("2 - Pievienot dīleri");
        Console.WriteLine("3 - Pievienot mašīnu");
        Console.WriteLine("4 - Parādīt visas mašīnas");
        Console.WriteLine("0 - Iziet");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Īpašnieka vārds: ");
                var ownerName = Console.ReadLine();
                Console.Write("Telefons: ");
                var phone = Console.ReadLine();
                db.Owners.Add(new Owner { Name = ownerName, Phone = phone });
                db.SaveChanges();
                Console.WriteLine("Īpašnieks pievienots!");
                break;

            case "2":
                Console.Write("Dīlera nosaukums: ");
                var dealerName = Console.ReadLine();
                Console.Write("Adrese: ");
                var address = Console.ReadLine();
                db.Dealers.Add(new Dealer { Name = dealerName, Address = address });
                db.SaveChanges();
                Console.WriteLine("Dīleris pievienots!");
                break;

            case "3":
                Console.Write("Marka: ");
                var brand = Console.ReadLine();
                Console.Write("Modelis: ");
                var model = Console.ReadLine();
                Console.Write("Gads: ");
                int year = int.Parse(Console.ReadLine());

                Console.Write("Īpašnieka ID: ");
                int ownerId = int.Parse(Console.ReadLine());

                Console.Write("Dīlera ID: ");
                int dealerId = int.Parse(Console.ReadLine());

                db.Cars.Add(new Car
                {
                    Brand = brand,
                    Model = model,
                    Year = year,
                    OwnerId = ownerId,
                    DealerId = dealerId
                });
                db.SaveChanges();
                Console.WriteLine("Mašīna pievienota!");
                break;

            case "4":
                var cars = db.Cars
                    .Include(c => c.Owner)
                    .Include(c => c.Dealer)
                    .ToList();

                Console.WriteLine("\n--- Mašīnas ---");
                foreach (var car in cars)
                {
                    Console.WriteLine($"{car.CarId}. {car.Brand} {car.Model}, {car.Year} - " +
                                      $"Īpašnieks: {car.Owner?.Name}, Dīleris: {car.Dealer?.Name}");
                }
                break;

            case "0":
                running = false;
                break;

            default:
                Console.WriteLine("Nepareiza izvēle!");
                break;
        }
    }
}
