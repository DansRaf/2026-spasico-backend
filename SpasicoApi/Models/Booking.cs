namespace SpasicoApi.Models;
public class Booking {
    public int Id { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public string Status { get; set; } = "Pending"; 
    public bool IsDeleted { get; set; } = false;
}