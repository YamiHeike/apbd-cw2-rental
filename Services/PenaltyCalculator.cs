using Rental.Models.Penalties;
using Rental.Models.Rentals;

namespace Rental.Services
{
    public class PenaltyCalculator(IEnumerable<IPenalty> penalties)
    {
        private readonly IEnumerable<IPenalty> _penalties = penalties;
        public decimal CalculateFor(EquipmentRental rental)
        {
            return _penalties
                .Aggregate(0m, (total, penalty) => total + penalty.CalculatePenalty(rental));
    
        }
    }
}