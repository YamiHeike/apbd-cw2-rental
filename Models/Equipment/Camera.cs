namespace Rental.Models.Equipment
{
    public class Camera(string name, float resolution, bool hasInterchangeableLens, string sensorType) : Equipment(name)
    {
        public float SensorResolutionMp { get; } = resolution;
        public bool HasInterchangeableLens { get; } = hasInterchangeableLens;
        public string SensorType { get; } = sensorType;
    }
}