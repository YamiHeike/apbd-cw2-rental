using Rental.Enums;

namespace Rental.Models
{
    public class Laptop(string name, int ramGb, string processor, OS system) : Equipment(name)
    {
        public int RamGb { get; private set; } = ramGb;
        public string Processor { get; private set; } = processor;
        public OS System { get; private set; } = system;
    }
}