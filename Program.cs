
using Rental.Repositories.InMemory;
using Rental.Services;
using Rental.Models.Equipment;
using Rental.Models.Users;
using Rental.Models.Penalties;
using Rental.Enums;

// 1. Inicjalizacja repozytoriów i serwisów

var equipmentRepository = new EquipmentRepository([]);
var userRepository = new UserRepository([]);
var rentalRepository = new RentalRepository([]);

var equipmentService = new EquipmentService(equipmentRepository);
var userService = new UserService(userRepository);

var penalties = new List<IPenalty>
{
    new PerDayPenalty()
};

var penaltyCalculator = new PenaltyCalculator(penalties);

var rentalService = new RentalService(
    rentalRepository,
    equipmentService,
    userService,
    penaltyCalculator
);

var reportService = new ReportService(
    equipmentService,
    userService,
    rentalService
);

// 2. Dodanie sprzętu

Console.WriteLine("=== DODAWANIE SPRZĘTU ===");

Laptop dell = new("Dell Latitude", 16, "Intel Core i7", OS.Windows);
Laptop macbook = new("MacBook Pro", 32, "M5", OS.MacOS);
Projector epson = new("Epson EB-FH06", "Full HD", 3500, ["HDMI", "USB"]);
Camera nikon = new("Nikon Z6", 24.5f, true, "CMOS");

equipmentService.AddEquipment(dell);
equipmentService.AddEquipment(macbook);
equipmentService.AddEquipment(epson);
equipmentService.AddEquipment(nikon);

// 3. Dodanie użytkowników

Console.WriteLine("\n=== DODAWANIE UŻYTKOWNIKÓW ===");

User anna = new("Anna", "Nowak", "anowak", UserRole.Student);
User piotr = new("Piotr", "Kowalski", "pkowalski", UserRole.Student);
User maria = new("Maria", "Wiśniewska", "mwisniewska", UserRole.Employee);

userService.AddUser(anna);
userService.AddUser(piotr);
userService.AddUser(maria);

// 4. Oznaczenie projektora jako niedostępnego

equipmentService.MarkUnavailable(epson.Id);

// 5. Poprawne wypożyczenie sprzętu

Console.WriteLine("\n=== POPRAWNE WYPOŻYCZENIE ===");

rentalService.RentEquipment(
    dell.Id,
    anna.Id,
    DateTime.UtcNow.AddDays(7)
);

Console.WriteLine("Anna wypożyczyła laptop Dell.");

// 6. Próba wypożyczenia niedostępnego sprzętu

Console.WriteLine("\n=== PRÓBA NIEPOPRAWNEJ OPERACJI ===");

try
{
    rentalService.RentEquipment(
        epson.Id,
        piotr.Id,
        DateTime.UtcNow.AddDays(7)
    );
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Operacja odrzucona: {ex.Message}");
}

// 7. Próba przekroczenia limitu wypożyczeń

rentalService.RentEquipment(
    macbook.Id,
    anna.Id,
    DateTime.UtcNow.AddDays(7)
);

try
{
    rentalService.RentEquipment(
        nikon.Id,
        anna.Id,
        DateTime.UtcNow.AddDays(7)
    );
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Operacja odrzucona: {ex.Message}");
}

// 8. Zwrot sprzętu w terminie

Console.WriteLine("\n=== ZWROT W TERMINIE ===");

// Wyszukujemy aktywne wypożyczenie Anny
var annaRentals = rentalService.GetActiveRentalsFor(anna.Id);
var dellRental = annaRentals.First(r => r.EquipmentId == dell.Id);

rentalService.ReturnEquipment(dellRental.Id);

Console.WriteLine(
    $"Laptop Dell zwrócony. Kara: {rentalService.CalculatePenalty(dellRental.Id)} zł"
);

// 9. Zwrot opóźniony

Console.WriteLine("\n=== ZWROT OPÓŹNIONY ===");


rentalService.RentEquipment(
    nikon.Id,
    maria.Id,
    DateTime.UtcNow.AddDays(3)
);

var mariaRentals = rentalService.GetActiveRentalsFor(maria.Id);
var nikonRental = mariaRentals.First(r => r.EquipmentId == nikon.Id);

rentalService.ReturnEquipment(nikonRental.Id, DateTime.UtcNow.AddDays(7));

var penalty = rentalService.CalculatePenalty(nikonRental.Id);

Console.WriteLine($"Aparat Nikon zwrócony po terminie.");
Console.WriteLine($"Naliczona kara: {penalty} zł");

// 10. Raport końcowy

Console.WriteLine("\n=== RAPORT KOŃCOWY ===");

var report = reportService.GenerateReport();

Console.WriteLine($"Wszystkie urządzenia: {report.TotalEquipment}");
Console.WriteLine($"Dostępne urządzenia: {report.AvailableEquipment}");
Console.WriteLine($"Wypożyczone urządzenia: {report.RentedEquipment}");
Console.WriteLine($"Niedostępne urządzenia: {report.UnavailableEquipment}");

Console.WriteLine($"\nWszyscy użytkownicy: {report.TotalUsers}");
Console.WriteLine($"Studenci: {report.StudentUsers}");
Console.WriteLine($"Pracownicy: {report.EmployeeUsers}");

Console.WriteLine($"\nWszystkie wypożyczenia: {report.TotalRentals}");
Console.WriteLine($"Aktywne wypożyczenia: {report.ActiveRentals}");
Console.WriteLine($"Zwrócone po terminie: {report.OverdueRentals}");

Console.WriteLine($"\nSuma naliczonych kar: {report.TotalPenalties} zł");
