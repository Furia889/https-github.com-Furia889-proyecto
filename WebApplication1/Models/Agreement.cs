namespace WebApplication1.Models
{
    public class Agreement
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }

        public ICollection<AgreementHours> AgreementHours { get; set; }
        public ICollection<AgreementHoliday> AgreementHolidays { get; set; }
    }
}