namespace TransportRegistrator.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public List<Transport> Transports { get; set; } = new List<Transport>();
    }
}