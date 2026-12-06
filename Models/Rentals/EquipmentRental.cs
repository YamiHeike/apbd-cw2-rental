namespace Rental.Models.Rentals
{
    public class EquipmentRental(Guid userId, Guid equipmentId, DateTime rentalDate, DateTime dueDate)
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Guid UserId { get; } = userId;
        public Guid EquipmentId { get; } = equipmentId;
        public DateTime RentalDate { get; } = rentalDate;
        public DateTime DueDate { get; } = dueDate;
        public DateTime? ReturnDate { get; private set; } = null;
        public bool IsActive => ReturnDate == null;
        public bool IsOverdue => ReturnDate == null && DueDate < DateTime.UtcNow;
        public bool WasReturnedOverdue => ReturnDate != null && ReturnDate > DueDate;

        public void Return()
        {
            Return(DateTime.UtcNow);
        }

        public void Return(DateTime returnDate)
        {
            if(!IsActive)
            {
                throw new InvalidOperationException("Rental has already been returned.");
            }
            ReturnDate = returnDate;
        }
    }
}
