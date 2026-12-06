using Rental.Models.Rentals;

namespace Rental.Models.Penalties
{
    public class PerDayPenalty : IPenalty
    {
        private readonly decimal PenaltyPerDay = 10.0m;
        public decimal CalculatePenalty(EquipmentRental rental)
        {
            var returnDate = rental.ReturnDate ?? DateTime.UtcNow;
            var daysLate = (returnDate - rental.DueDate).Days;
            return daysLate > 0 ? daysLate * PenaltyPerDay : 0;
        }
    }
}
