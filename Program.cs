using Rental.Models;

Laptop laptop = new("MacBook PRO", 32, "M5", Rental.Enums.OS.MacOS);

Console.WriteLine($"Nazwa: {laptop.Name}");
Console.WriteLine($"RAM: {laptop.RamGb} GB");
Console.WriteLine($"Procesor: {laptop.Processor}");
Console.WriteLine($"System operacyjny: {laptop.System}");
Console.WriteLine($"ID: {laptop.Id}");
Console.WriteLine($"Status: {laptop.Status}");

laptop.MarkUnavailable();
Console.WriteLine($"Status: {laptop.Status}");

laptop.UpgradeRam(64);
Console.WriteLine($"RAM: {laptop.RamGb} GB");


