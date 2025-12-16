namespace TransportRegistrator.Models
{
    public class Transport
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public double FuelTankCapacity { get; set; }
        public double FuelConsumption { get; set; }
        public double Speed { get; set; }
        public string FuelType { get; set; } = string.Empty;
        public double Weight { get; set; }
        public int UserId { get; set; }

        // Навигационное свойство для пользователя
        public User User { get; set; } = null!;
    }
}