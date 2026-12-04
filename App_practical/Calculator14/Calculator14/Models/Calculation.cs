
namespace Calculator14.Models
{
    public class Calculation
    {
        public int Id { get; set; }

        public double FirstNumber { get; set; }

        public double SecondNumber { get; set; }

        public string Operation { get; set; } = "";

        public double Result { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
