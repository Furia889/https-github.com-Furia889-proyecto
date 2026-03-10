namespace WebApplication1.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool Status { get; set; }

        public ICollection<UserCompany> UserCompanies { get; set; }
        public ICollection<UserHoliday> Holidays { get; set; }
        public ICollection<UserHours> Hours { get; set; }
        public ICollection<UserExtraHours> ExtraHours { get; set; }
    }
}