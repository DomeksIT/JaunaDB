using CarConsoleApp;
using CarConsoleApp.Models;
using Microsoft.EntityFrameworkCore;
Console.WriteLine("CAR CONSOLE APP");
using var db = new CarDbContext();
db.Database.EnsureCreated();

bool running = true;
while (running)
{
    Console.WriteLine("\nIzvēlies darbību:");
    Console.WriteLine("1:Pievienot īpašnieku");
    Console.WriteLine("2:Pievienot dīleri");
    Console.WriteLine("3:Pievienot mašīnu");
    Console.WriteLine("4:Parādīt visas mašīnas");
    Console.WriteLine("5:LINQ vaicājumi");
    Console.WriteLine("6:Testēt kaskādes dzēšanu"); 
    Console.WriteLine("0: Iziet");
    Console.Write("Tava izvēle: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Īpašnieka vārds: ");
            var ownerName = Console.ReadLine();
            Console.Write("Telefons: ");
            var phone = Console.ReadLine();
            db.Owners.Add(new Owner { Name = ownerName ?? string.Empty, Phone = phone });
            db.SaveChanges();
            Console.WriteLine("Īpašnieks pievienots!");
            break;

        case "2":
            Console.Write("Dīlera nosaukums: ");
            var dealerName = Console.ReadLine();
            Console.Write("Adrese: ");
            var address = Console.ReadLine();
            db.Dealers.Add(new Dealer { Name = dealerName ?? string.Empty, Address = address });
            db.SaveChanges();
            Console.WriteLine("Dīleris pievienots!");
            break;

        case "3":
            Console.Write("Marka: ");
            var brand = Console.ReadLine();
            Console.Write("Modelis: ");
            var model = Console.ReadLine();
            Console.Write("Gads: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            { Console.WriteLine("Nekorekts gads!"); break; }

            Console.Write("Īpašnieka ID: ");
            if (!int.TryParse(Console.ReadLine(), out int ownerId))
            { Console.WriteLine("Nekorekts ID!"); break; }

            Console.Write("Dīlera ID: ");
            if (!int.TryParse(Console.ReadLine(), out int dealerId))
            { Console.WriteLine("Nekorekts ID!"); break; }

            db.Cars.Add(new Car
            {
                Brand = brand ?? string.Empty,
                Model = model ?? string.Empty,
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
                .OrderBy(c => c.CarId)
                .ToList();

            Console.WriteLine("\nMAŠĪNU SARAKSTS");
            if (!cars.Any()) Console.WriteLine("Nav datu.");
            foreach (var car in cars)
                Console.WriteLine($"{car.CarId}. {car.Brand} {car.Model} ({car.Year}) — Īpašnieks: {car.Owner?.Name}, Dīleris: {car.Dealer?.Name}");
            break;

        case "5":
            Console.WriteLine("\nLINQ VAICĀJUMI");
            Console.WriteLine("1:Atrast mašīnas pēc markas (ievade)");
            Console.WriteLine("2:Saskaitīt mašīnas pēc īpašnieka (ievade)");
            Console.WriteLine("3:Atrast mašīnas jaunākas par gadu (ievade)");
            Console.WriteLine("4:Dīleri ar mašīnu skaitu (bez ievades)");
            Console.WriteLine("5:Vecākā mašīna (bez ievades)");
            Console.WriteLine("6:Vidējais auto vecums (bez ievades)");
            Console.Write("Izvēle: ");
            var q = Console.ReadLine();

            switch (q)
            {
                case "1":
                    Console.Write("Ievadi marku: ");
                    var searchBrand = Console.ReadLine();
                    var carsByBrand = db.Cars.Where(c => c.Brand == searchBrand).OrderBy(c => c.Year).ToList();
                    if (!carsByBrand.Any()) Console.WriteLine("Nav rezultātu.");
                    foreach (var c in carsByBrand)
                        Console.WriteLine($"{c.Brand} {c.Model} ({c.Year})");
                    break;

                case "2":
                    Console.Write("Ievadi īpašnieka ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int oid))
                    { Console.WriteLine("Nekorekts ID!"); break; }
                    var ownerCars = db.Cars.Count(c => c.OwnerId == oid);
                    Console.WriteLine($"Īpašniekam ir {ownerCars} mašīna(s).");
                    break;

                case "3":
                    Console.Write("Ievadi minimālo gadu: ");
                    if (!int.TryParse(Console.ReadLine(), out int yearSearch))
                    { Console.WriteLine("Nekorekts gads!"); break; }
                    var newerCars = db.Cars.Where(c => c.Year >= yearSearch).OrderByDescending(c => c.Year).ToList();
                    if (!newerCars.Any()) Console.WriteLine("Nav rezultātu.");
                    foreach (var c in newerCars)
                        Console.WriteLine($"{c.Brand} {c.Model} ({c.Year})");
                    break;

                case "4":
                    var dealers = db.Cars.Include(c => c.Dealer).AsEnumerable()
                        .GroupBy(c => c.Dealer?.Name ?? "(nav dīlera)")
                        .Select(g => new { Dealer = g.Key, Count = g.Count() });
                    foreach (var d in dealers)
                        Console.WriteLine($"{d.Dealer}: {d.Count} mašīnas");
                    break;

                case "5":
                    var oldest = db.Cars.OrderBy(c => c.Year).FirstOrDefault();
                    Console.WriteLine(oldest == null
                        ? "Nav datu."
                        : $"Vecākā mašīna: {oldest.Brand} {oldest.Model} ({oldest.Year})");
                    break;

                case "6":
                    var avgAge = db.Cars.Any() ? db.Cars.Average(c => DateTime.Now.Year - c.Year) : 0;
                    Console.WriteLine($"Vidējais auto vecums: {avgAge:F1} gadi");
                    break;

                default:
                    Console.WriteLine("Nepareiza izvēle!");
                    break;
            }
            break;

        case "6":
            Console.WriteLine("TEST: KASKĀDES DZĒŠANA");
            Console.Write("Ievadi īpašnieka ID, kuru dzēst: ");
            if (!int.TryParse(Console.ReadLine(), out int delId))
            {
                Console.WriteLine("Nekorekts ID!");
                break;
            }
            var owner = db.Owners.Include(o => o.Cars).FirstOrDefault(o => o.OwnerId == delId);
            if (owner == null)
            {
                Console.WriteLine("Šāds īpašnieks nav atrasts.");
                break;
            }

            Console.WriteLine($"Dzēsīsim īpašnieku '{owner.Name}' un visas viņa mašīnas ({owner.Cars.Count})...");
            db.Owners.Remove(owner);
            db.SaveChanges();
            Console.WriteLine("Īpašnieks un viņa mašīnas izdzēstas!");
            break;

        case "0":
            running = false;
            Console.WriteLine("Programma beidzas.");
            break;

        default:
            Console.WriteLine("Nepareiza izvēle!");
            break;
    }
}
