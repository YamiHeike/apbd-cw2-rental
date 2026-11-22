using Rental.Models.Equipment;
using Rental.Models.Users;
using Rental.Models.Rentals;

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
Projector projector = new("ACER", "Full HD", 10_000, inputs);
Console.WriteLine($"Nazwa: {projector.Name}");
Console.WriteLine($"Rozdzielczość: {projector.Resolution}");
Console.WriteLine($"Jasność: {projector.Brightness} lumenów");
Console.WriteLine($"Czy ma wejście HDMI? {(projector.HasInput("HDMI") ? "TAK" : "NIE")}\n");

// Aparat - test
Camera camera = new("Nikon Z6", 24.5f, true, "CMOS");
Console.WriteLine($"Nazwa: {camera.Name}");
Console.WriteLine($"Rozdzielczość: {camera.SensorResolutionMp} MP");
Console.WriteLine($"Czy ma wymienną optykę? {(camera.HasInterchangeableLens ? "TAK" : "NIE")}");
Console.WriteLine($"Matryca: {camera.SensorType}\n");

// Użytkownik - test
User student = new("Jan", "Nowak", "jnowak", Rental.Enums.UserRole.Student);
User employee = new("Piotr", "Kowal", "pkowal", Rental.Enums.UserRole.Employee);

Console.WriteLine($"Imię i nazwisko studenta: {student.FirstName} {student.LastName}");
Console.WriteLine($"Login studenta: {student.Login}");
Console.WriteLine($"Limit wypożyczeń studenata: {student.RentalLimit}\n");

Console.WriteLine($"Imię i nazwisko pracownika: {employee.FirstName} {employee.LastName}");
Console.WriteLine($"Login pracownika: {employee.Login}");
Console.WriteLine($"Limit wypożyczeń pracownika: {employee.RentalLimit}");

// Wypożyczenie - test
EquipmentRental rental = new(student.Id, camera.Id, new DateTime(2026, 9, 1), DateTime.Today);
Console.WriteLine($"ID użyykownika: {rental.UserId}, Czy to student? {(rental.UserId == student.Id ? "TAK" : "NIE")}");
Console.WriteLine($"ID sprzętu: {rental.EquipmentId}, Czy to aparat? {(rental.EquipmentId == camera.Id ? "TAK" : "NIE")}");
Console.WriteLine($"Czy wypożyczenie jest aktywne? {rental.IsActive}");
Console.WriteLine($"Czy wypożyczenie jest zaległe? {rental.IsOverdue}");
Console.WriteLine($"Zwrócono po terminie? {rental.WasReturnedOverdue}");

rental.Return();
Console.WriteLine($"Czy wypożyczenie jest aktywne? {rental.IsActive}");
Console.WriteLine($"Czy wypożyczenie jest zaległe? {rental.IsOverdue}");
Console.WriteLine($"Zwrócono po terminie? {rental.WasReturnedOverdue}");