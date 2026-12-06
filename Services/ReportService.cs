using Rental.Models.Reports;
using Rental.Enums;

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

        public RentalReport GenerateReport()
        {
            var allStatuses = Enum.GetValues<EquipmentStatus>();
            var equipmentCounts = allStatuses.ToDictionary(status => status, status => _equipmentService.CountByStatus(status));
            var allRoles = Enum.GetValues<UserRole>();
            var userCounts = allRoles.ToDictionary(role => role, role => _userService.CountByRole(role));
            var totalRentals = _rentalService.TotalCount();
            var activeRentals = _rentalService.CountActive();
            var returnedOverdueRentals = _rentalService.GetReturnedOverdueRentals();
            var totalPenalties = returnedOverdueRentals
                .Sum(r => _rentalService.CalculatePenalty(r));

            return new RentalReport {
                TotalEquipment = equipmentCounts.Values.Sum(),
                AvailableEquipment = equipmentCounts[EquipmentStatus.Available],
                RentedEquipment = equipmentCounts[EquipmentStatus.Rented],
                UnavailableEquipment = equipmentCounts[EquipmentStatus.Unavailable],
                TotalUsers = userCounts.Values.Sum(),
                EmployeeUsers = userCounts[UserRole.Employee],
                StudentUsers = userCounts[UserRole.Student],
                TotalRentals = totalRentals,
                ActiveRentals = activeRentals,
                OverdueRentals = returnedOverdueRentals.Count,
                TotalPenalties = totalPenalties
            };
            
        }
    }
}