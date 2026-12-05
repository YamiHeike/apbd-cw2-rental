namespace Rental.Models.Reports
{
    public class RentalReport
    {
        public int TotalEquipment { get; init; }
        public int AvailableEquipment { get; init; }
        public int RentedEquipment { get; init; }
        public int UnavailableEquipment { get; init; }

        public int TotalUsers { get; init; }

        public int TotalRentals { get; init; }
        public int ActiveRentals { get; init; }
        public int OverdueRentals { get; init; }

        public decimal TotalPenalties { get; init; }
    }
}