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
            dueDate = ToUtc(dueDate);
            VerifyCanRent(userId);
            TryRent(equipmentId, dueDate);

            var rental = new EquipmentRental(userId, equipmentId, DateTime.UtcNow, dueDate);
            _rentalRepository.Add(rental);
        }

        public void ReturnEquipment(Guid rentalId)
        {
            var rental = _rentalRepository.GetById(rentalId) ?? throw new InvalidOperationException($"Rental with ID {rentalId} does not exist.");
            TryReturn(rental, DateTime.UtcNow);
        }

        public void ReturnEquipment(Guid rentalId, DateTime returnDate)
        {
            var rental = _rentalRepository.GetById(rentalId) ?? throw new InvalidOperationException($"Rental with ID {rentalId} does not exist.");
            TryReturn(rental, ToUtc(returnDate));
        }

        public List<EquipmentRental> GetActiveRentalsFor(Guid userId)
        {
            return [.. _rentalRepository.GetActiveRentalsByUserId(userId)];
        }

        public List<EquipmentRental> GetOverdueRentals()
        {
            return [.. _rentalRepository.GetOverdue()];
        }

        public List<EquipmentRental> GetActiveRentals()
        {
            return [.. _rentalRepository.GetActiveRentals()];
        }

        public List<EquipmentRental> GetReturnedOverdueRentals()
        {
            return [.. _rentalRepository.GetReturnedOverdue()];
        }

        public long TotalCount()
        {
            return _rentalRepository.TotalCount();
        }

        public long CountActive()
        {
            return _rentalRepository.CountActive();
        }

        public decimal CalculatePenalty(Guid rentalId)
        {
            var rental = _rentalRepository.GetById(rentalId) ?? throw new InvalidOperationException($"Rental with ID {rentalId} does not exist.");
            return CalculatePenalty(rental);
        }

        public decimal CalculatePenalty(EquipmentRental equipmentRental)
        {
            return _penaltyCalculator.CalculateFor(equipmentRental);
        }

        private void TryRent(Guid equipmentId, DateTime dueDate)
        {
            var equipment = _equipmentService.GetById(equipmentId) ?? throw new InvalidOperationException($"Equipment with ID '{equipmentId}' does not exist.");
            var now = DateTime.UtcNow;
            if(dueDate < now)
            {
                throw new InvalidOperationException($"Due date '{dueDate.Date}' cannot be in the past.");
            }

            equipment.Rent();
            _equipmentService.Update(equipment);
        }

        private void TryReturn(EquipmentRental rental, DateTime returnDate)
        {
            var equipment = _equipmentService.GetById(rental.EquipmentId) ?? throw new InvalidOperationException($"Equipment with ID '{rental.EquipmentId}' does not exist.");
            rental.Return(returnDate);
            equipment.MarkAvailable();

            _equipmentService.Update(equipment);
            _rentalRepository.Update(rental);
        }

        private static DateTime ToUtc(DateTime date) => date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Utc)
        };

        private void VerifyCanRent(Guid userId)
        {
            var user = _userService.GetById(userId) ?? throw new InvalidOperationException($"User with ID '{userId}' does not exist.");
            var userRentals = _rentalRepository.CountActiveRentalsByUserId(userId);
            
            if(userRentals >= user.RentalLimit)
            {
                throw new InvalidOperationException($"User with ID '{userId}' has reached their rental limit of {user.RentalLimit}.");
            }
        }
    }
}
