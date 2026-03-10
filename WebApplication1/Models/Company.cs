namespace WebApplication1.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CIF { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }

        public int? Fk_Company_Id { get; set; }
        public int? Fk_Rol_Id { get; set; }

        public ICollection<UserCompany> UserCompanies { get; set; }
        public ICollection<Agreement> Agreements { get; set; }
    }
}