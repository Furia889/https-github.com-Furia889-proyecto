namespace WebApplication1.Models
{
    public class UserExtraHours
    {
        public int Id { get; set; }

        public int Fk_User_Id { get; set; }
        public int Fk_Hour_Type_Id { get; set; }

        public User User { get; set; }
        public HourType HourType { get; set; }
    }
}