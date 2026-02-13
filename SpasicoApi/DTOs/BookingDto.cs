namespace SpasicoApi.DTOs;

// DTO untuk menerima data saat User membuat peminjaman baru
public record CreateBookingRequest(
    string RequesterName, 
    string RoomName, 
    DateTime BookingDate
);

// DTO untuk mengirim data balik ke User/Frontend (Response)
public record BookingResponse(
    int Id, 
    string RequesterName, 
    string RoomName, 
    DateTime BookingDate, 
    string Status
);