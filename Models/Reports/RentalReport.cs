namespace Rental.Models.Reports
{
    public class RentalReport
    {
        public long TotalEquipment { get; init; }
        public long AvailableEquipment { get; init; }
        public long RentedEquipment { get; init; }
        public long UnavailableEquipment { get; init; }

        public long TotalUsers { get; init; }
        public long EmployeeUsers { get; init; }
        public long StudentUsers { get; init; }

        public long TotalRentals { get; init; }
        public long ActiveRentals { get; init; }
        public long OverdueRentals { get; init; }

        public decimal TotalPenalties { get; init; }
    }
}