namespace PhotoStudioApi.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public Client? Client { get; set; }

        public int StudioRoomId { get; set; }

        public StudioRoom? StudioRoom { get; set; }

        public DateTime BookingDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "New";

        public string Comment { get; set; } = string.Empty;
    }
}