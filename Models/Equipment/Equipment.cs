
namespace Rental.Models.Equipment
{

    using Rental.Enums;
    
    public abstract class Equipment(string name)
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; private set; } = name;

        public EquipmentStatus Status { get; private set; } = EquipmentStatus.Available;

        public void MarkAvailable()
        {
            
            Status = EquipmentStatus.Available;
        }

        public void MarkUnavailable()
        {
            if(Status == EquipmentStatus.Rented)
            {
                throw new InvalidOperationException("Cannot make rented object unavailable");
            }

            Status = EquipmentStatus.Unavailable;
        }

        public void Rent()
        {
            if(Status != EquipmentStatus.Available)
            {
                throw new InvalidOperationException("Cannot rent object that is not available");
            }
            Status = EquipmentStatus.Rented;
        }
    }
}