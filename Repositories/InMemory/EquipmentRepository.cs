using Rental.Enums;
using Rental.Models.Equipment;
using Rental.Repositories.Interfaces;

namespace Rental.Repositories.InMemory
{
    public class EquipmentRepository(Dictionary<Guid, Equipment> equipments) : IEquipmentRepository
    {
        private readonly Dictionary<Guid, Equipment> Equipments = new(equipments);
        public void Add(Equipment equipment)
        {
            Equipments.Add(equipment.Id, equipment);
        }

        public IEnumerable<Equipment> GetAll()
        {
            return Equipments.Values;
        }

        public IEnumerable<Equipment> GetAvailable()
        {
            return Equipments.Values
                .Where(e => e.Status == Enums.EquipmentStatus.Available);
        }

        public long CountByStatus(EquipmentStatus status)
        {
            return Equipments.Values.Count(e => e.Status == status);
        }

        public Equipment? GetById(Guid equipmentId)
        {
            return Equipments.TryGetValue(equipmentId, out var equipment) ? equipment : null;
        }

        public void Update(Equipment equipment)
        {
            if(!Equipments.ContainsKey(equipment.Id))
            {
                throw new KeyNotFoundException($"Equipment with ID {equipment.Id} not found.");
            }
            Equipments[equipment.Id] = equipment;
        }

        public bool Exists(Guid equipmentId)
        {
            return Equipments.ContainsKey(equipmentId);
        }
    }
}