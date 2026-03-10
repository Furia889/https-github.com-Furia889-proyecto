namespace WebApplication1.Models
{
    public class UserHoliday
    {
        public int Id { get; set; }

        public int Fk_User_Id { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

        public User User { get; set; }
    }
}