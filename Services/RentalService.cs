using Rental.Enums;
using Rental.Models.Rentals;
using Rental.Repositories.Interfaces;

namespace Rental.Services
{
    public class RentalService(
        IRentalRepository rentalRepository, 
        EquipmentService equipmentService, 
        UserService userService,
        PenaltyCalculator penaltyCalculator)
    {
        private readonly IRentalRepository _rentalRepository = rentalRepository;
        private readonly EquipmentService _equipmentService = equipmentService;
        private readonly UserService _userService = userService;
        private readonly PenaltyCalculator _penaltyCalculator = penaltyCalculator;

        public void RentEquipment(Guid equipmentId, Guid userId, DateTime dueDate)
        {
            if(!CanRent(userId))
            {
                throw new InvalidOperationException($"User with ID '{userId}' has reached the rental limit.");
            }

            TryRent(equipmentId, dueDate);

            var rental = new EquipmentRental(userId, equipmentId, DateTime.UtcNow, dueDate);
            _rentalRepository.Add(rental);
        }

        private void TryRent(Guid equipmentId, DateTime dueDate)
        {
            var equipment = _equipmentService.GetById(equipmentId) ?? throw new InvalidOperationException($"Equipment with ID '{equipmentId}' does not exist.");
            if(equipment.Status != EquipmentStatus.Available)
            {
                throw new InvalidOperationException($"Equipment with ID '{equipmentId}' is not available for rent.");
            }
            var now = DateTime.Now;
            if(dueDate < now)
            {
                throw new InvalidOperationException($"Due date '{dueDate.Date}' cannot be in the past.");
            }

            equipment.Rent();
            _equipmentService.Update(equipment);
        }

        private bool CanRent(Guid userId)
        {
            var user = _userService.GetById(userId) ?? throw new InvalidOperationException($"User with ID '{userId}' does not exist.");
            var userRentals = _rentalRepository.CountActiveRentalsByUserId(userId);
            
            return userRentals < user.RentalLimit;
        }
    }
}