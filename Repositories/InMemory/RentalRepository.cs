using Rental.Models.Rentals;
using Rental.Repositories.Interfaces;

namespace Rental.Repositories.InMemory
{
    public class RentalRepository(Dictionary<Guid, EquipmentRental> rentals) : IRentalRepository
    {
        private readonly Dictionary<Guid, EquipmentRental> Rentals = new(rentals);

        public void Add(EquipmentRental rental)
        {
            Rentals.Add(rental.Id, rental);
        }

        public IEnumerable<EquipmentRental> GetAll()
        {
            return Rentals.Values;
        }

        public EquipmentRental? GetById(Guid rentalId)
        {
            return Rentals.TryGetValue(rentalId, out var rental) ? rental : null;
        }

        public IEnumerable<EquipmentRental> GetActiveRentalsByUserId(Guid userId)
        {
            return Rentals.Values
                .Where(r => r.UserId == userId && r.IsActive);
        }

        public IEnumerable<EquipmentRental> GetOverdue()
        {
            return Rentals.Values
                .Where(r => r.IsOverdue);
        }

        public void Update(EquipmentRental rental)
        {
            if(!Rentals.ContainsKey(rental.Id))
            {
                throw new KeyNotFoundException($"Rental with ID {rental.Id} not found.");
            }
            Rentals[rental.Id] = rental;
        }

        public long CountActiveRentalsByUserId(Guid userId)
        {
            return Rentals.Values.Count(r => r.UserId == userId && r.ReturnDate == null);
        }

        public long TotalCount()
        {
            return Rentals.Count;
        }

        public long CountActive()
        {
            return Rentals.Values.Count(r => r.IsActive);
        }

        public IEnumerable<EquipmentRental> GetActiveRentals()
        {
            return Rentals.Values.Where(r => r.IsActive);
        }

        public IEnumerable<EquipmentRental> GetReturnedOverdue()
        {
            return Rentals.Values.Where(r => r.WasReturnedOverdue);
        }
    }
}