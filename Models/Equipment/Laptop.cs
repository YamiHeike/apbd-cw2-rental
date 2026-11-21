using Rental.Enums;

namespace Rental.Models.Equipment
{
    public class Laptop(string name, int ramGb, string processor, OS system) : Equipment(name)
    {
        public int RamGb { get; private set; } = ramGb;
        public string Processor { get; } = processor;
        public OS System { get; } = system;

        public void UpgradeRam(int newRamGb)
        {
            if(newRamGb <= RamGb)
            {
                throw new InvalidOperationException("New RAM capacity must be greater than current RAM capacity");
            }

            RamGb = newRamGb;
        }
    }
}