using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpasicoApi.Data;
using SpasicoApi.DTOs;
using SpasicoApi.Models;

namespace SpasicoApi.Controllers;

[ApiController]
[Route("api/[controller]")] // Alamat API akan menjadi api/Booking
public class BookingController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Booking (Melihat daftar peminjaman)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingResponse>>> GetBookings()
    {
        // Hanya ambil data yang IsDeleted-nya false
        var bookings = await _context.Bookings
            .Where(b => !b.IsDeleted)
            .ToListAsync();

        return Ok(bookings.Select(b => new BookingResponse(
            b.Id, b.RequesterName, b.RoomName, b.BookingDate, b.Status)));
    }

    // POST: api/Booking (Menambah peminjaman baru)
    [HttpPost]
    public async Task<ActionResult<BookingResponse>> CreateBooking(CreateBookingRequest request)
    {
        var booking = new Booking
        {
            RequesterName = request.RequesterName,
            RoomName = request.RoomName,
            BookingDate = request.BookingDate,
            Status = "Pending"
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var response = new BookingResponse(
            booking.Id, booking.RequesterName, booking.RoomName, booking.BookingDate, booking.Status);

        return CreatedAtAction(nameof(GetBookings), new { id = booking.Id }, response);
    }

    // ... (code sebelumnya: constructor, GetBookings, CreateBooking)

    // PUT: api/Booking/{id}/status (Mengubah status peminjaman)
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
    {
        var booking = await _context.Bookings.FindAsync(id);

        if (booking == null || booking.IsDeleted) return NotFound();

        // Validasi nilai status sesuai Acceptance Criteria
        var validStatuses = new[] { "Waiting", "Approved", "Rejected" };
        if (!validStatuses.Contains(newStatus))
        {
            return BadRequest("Status harus berupa: Waiting, Approved, atau Rejected.");
        }

        booking.Status = newStatus;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // 4. DELETE: api/Booking/{id} (Soft Delete peminjaman)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);

        if (booking == null) return NotFound();

        // Mekanisme Soft Delete: ubah flag IsDeleted menjadi true
        booking.IsDeleted = true;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}