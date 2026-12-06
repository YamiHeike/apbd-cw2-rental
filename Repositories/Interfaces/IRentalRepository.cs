using Rental.Models.Rentals;

namespace Rental.Repositories.Interfaces
{
    public interface IRentalRepository
    {
        EquipmentRental? GetById(Guid rentalId);
        IEnumerable<EquipmentRental> GetAll();
        IEnumerable<EquipmentRental> GetActiveRentalsByUserId(Guid userId);
        IEnumerable<EquipmentRental> GetOverdue();
        IEnumerable<EquipmentRental> GetActiveRentals();
        IEnumerable<EquipmentRental> GetReturnedOverdue();
        void Add(EquipmentRental rental);
        void Update(EquipmentRental rental);
        long TotalCount();
        long CountActive();
        long CountActiveRentalsByUserId(Guid userId);
    }
}