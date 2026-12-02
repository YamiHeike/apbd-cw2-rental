using Rental.Models.Rentals;

namespace Rental.Repositories.Interfaces
{
    public interface IRentalRepository
    {
        EquipmentRental? GetById(Guid rentalId);
        IEnumerable<EquipmentRental> GetAll();
        void Add(EquipmentRental rental);
        void Update(EquipmentRental rental);
        long CountActiveRentalsByUserId(Guid userId);
    }
}