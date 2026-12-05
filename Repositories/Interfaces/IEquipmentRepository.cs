using Rental.Models.Equipment;

namespace Rental.Repositories.Interfaces
{
    public interface IEquipmentRepository
    {
        Equipment? GetById(Guid equipmentId);
        IEnumerable<Equipment> GetAll();
        IEnumerable<Equipment> GetAvailable();
        void Add(Equipment equipment);
        void Update(Equipment equipment);
        bool Exists(Guid equipmentId);
    }
}
