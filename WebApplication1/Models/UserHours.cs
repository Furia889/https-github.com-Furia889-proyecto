namespace WebApplication1.Models
{
    public class UserHours
    {
        public int Id { get; set; }

        public int Fk_User_Id { get; set; }
        public int Fk_Hour_Type_Id { get; set; }

        public DateTime Date { get; set; }
        public decimal Hours { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

        public User User { get; set; }
        public HourType HourType { get; set; }
    }
}