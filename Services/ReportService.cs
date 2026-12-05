namespace Rental.Services
{
    public class ReportService(
        EquipmentService equipmentService,
        UserService userService,
        RentalService rentalService
    )
    {
        private readonly EquipmentService _equipmentService = equipmentService;
        private readonly UserService _userService = userService;
        private readonly RentalService _rentalService = rentalService;
    }
}