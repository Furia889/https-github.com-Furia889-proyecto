namespace WebApplication1.Models
{
    public class HourType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool Bidirectional { get; set; }
        public decimal Equivalent { get; set; }
        public string Description { get; set; }

        public ICollection<UserHours> UserHours { get; set; }
    }
}