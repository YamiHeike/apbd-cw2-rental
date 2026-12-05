using Rental.Models.Rentals;

namespace Rental.Models.Penalties
{
    public interface IPenalty
    {
        decimal CalculatePenalty(EquipmentRental rental);
    }
}