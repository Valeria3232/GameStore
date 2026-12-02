namespace GameStore.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public decimal TotalSum { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
