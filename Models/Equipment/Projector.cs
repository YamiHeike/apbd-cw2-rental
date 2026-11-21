namespace Rental.Models.Equipment
{
    public class Projector(string name, string resolution, float brightness, List<string> inputs) : Equipment(name)
    {
        public string Resolution { get; } = resolution;
        public float Brightness { get; } = brightness;
        public IReadOnlyList<string> Inputs { get; } = inputs.AsReadOnly();

        public bool HasInput(string inputType)
        {
            return Inputs.Any(input => input.Equals(inputType, StringComparison.OrdinalIgnoreCase));
        }
    }
}