namespace WebApplication1.Models
{
    public class UserCompany
    {
        public int Id { get; set; }

        public int Fk_User_Id { get; set; }
        public int Fk_Company_Id { get; set; }
        public int Fk_Rol_Id { get; set; }

        public User User { get; set; }
        public Company Company { get; set; }
        public Rol Rol { get; set; }
    }
}