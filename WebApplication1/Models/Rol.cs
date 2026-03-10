namespace WebApplication1.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<UserCompany> UserCompanies { get; set; }
    }
}