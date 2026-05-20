namespace MessengerApp.Models
{
    public class Report
    {
        public int Id { get; set; }

        public int MessageId { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; } = "Created";
    }
}