using Rental.Models;

// Laptop - test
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
Console.WriteLine($"RAM: {laptop.RamGb} GB\n");

// Projektor - test
List<string> inputs = [ "HDMI", "VGA", "USB-C" ];
Projector projector = new("Projektor A", "Full HD", 10_000, inputs);
Console.WriteLine($"Nazwa: {projector.Name}");
Console.WriteLine($"Rozdzielczość: {projector.Resolution}");
Console.WriteLine($"Jasność: {projector.Brightness} lumenów");
Console.WriteLine($"Czy ma wejście HDMI? {(projector.HasInput("HDMI") ? "TAK" : "NIE")}");
