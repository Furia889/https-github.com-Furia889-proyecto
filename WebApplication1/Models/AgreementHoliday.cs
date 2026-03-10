namespace WebApplication1.Models
{
    public class AgreementHoliday
    {
        public int Id { get; set; }

        public int Fk_Agreement_Id { get; set; }

        public decimal MondayHours { get; set; }
        public decimal TuesdayHours { get; set; }
        public decimal WednesdayHours { get; set; }
        public decimal ThursdayHours { get; set; }
        public decimal FridayHours { get; set; }
        public decimal SaturdayHours { get; set; }
        public decimal SundayHours { get; set; }

        public Agreement Agreement { get; set; }
    }
}