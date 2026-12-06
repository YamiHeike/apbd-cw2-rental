using Rental.Enums;
using Rental.Models.Equipment;
using Rental.Repositories.Interfaces;

namespace Rental.Services
{
    public class EquipmentService(IEquipmentRepository equipmentRepository)
    {
        private readonly IEquipmentRepository _equipmentRepository = equipmentRepository;

        public Equipment? GetById(Guid id)
        {
            return _equipmentRepository.GetById(id);
        }

        public void MarkUnavailable(Guid equipmentId)
        {
            var equipment = _equipmentRepository.GetById(equipmentId) ?? throw new InvalidOperationException($"Equipment with ID {equipmentId} does not exist.");
            equipment.MarkUnavailable();
            _equipmentRepository.Update(equipment);
        }

        public void AddEquipment(Equipment equipment)
        {
            ValidateNewEquipment(equipment);
            _equipmentRepository.Add(equipment);
        }

        public void Update(Equipment equipment)
        {
            ArgumentNullException.ThrowIfNull(equipment, nameof(equipment));
            if (!_equipmentRepository.Exists(equipment.Id))
            {
                throw new InvalidOperationException($"Equipment with ID {equipment.Id} does not exist.");
            }
            _equipmentRepository.Update(equipment);
        }

        public IEnumerable<Equipment> GetAll()
        {
            return _equipmentRepository.GetAll();
        }

        public IEnumerable<Equipment> GetAvailableEquipment()
        {
            return _equipmentRepository.GetAvailable();
        }

        public long CountByStatus(EquipmentStatus status)
        {
            return _equipmentRepository.CountByStatus(status);
        }


        private void ValidateNewEquipment(Equipment equipment)
        {
            ArgumentNullException.ThrowIfNull(equipment, nameof(equipment));
            if (string.IsNullOrWhiteSpace(equipment.Name))
            {
                throw new ArgumentException("Equipment name cannot be empty.", nameof(equipment));
            }

            if(_equipmentRepository.Exists(equipment.Id))
            {
                throw new InvalidOperationException($"Equipment with ID {equipment.Id} already exists.");
            }
        }
    }
}