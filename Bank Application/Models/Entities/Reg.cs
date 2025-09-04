namespace Bank_Application.Models.Entities
{
    public class Reg
    {
        public int Id { get; set; }

        public string name { get; set; } = string.Empty;
        public string uname { get; set; } = string.Empty;
        public string pass { get; set; } = string.Empty;

        public double balance { get; set; } = 0.00;
    }
}
