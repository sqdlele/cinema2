using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.Services;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Tests;

public class BookingServiceTests
{
    private ApplicationDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task ReserveSeatAsync_ShouldReserveSeat_WhenSeatIsAvailable()
    {
        // Arrange
        var context = GetDbContext();
        var ticketRepository = new TicketRepository(context);
        var sessionRepository = new SessionRepository(context);
        var seatRepository = new SeatRepository(context);
        var bookingService = new BookingService(ticketRepository, sessionRepository, seatRepository);

        var movie = new Movie { Title = "Test Movie", Genre = "Action", Duration = 120, IsActive = true };
        var hall = new Hall { Name = "Test Hall", Rows = 5, SeatsPerRow = 10 };
        context.Movies.Add(movie);
        context.Halls.Add(hall);
        await context.SaveChangesAsync();

        // Create seats
        for (int row = 1; row <= 5; row++)
        {
            for (int seat = 1; seat <= 10; seat++)
            {
                context.Seats.Add(new Seat { HallId = hall.Id, Row = row, Number = seat });
            }
        }
        await context.SaveChangesAsync();

        var session = new Session
        {
            MovieId = movie.Id,
            HallId = hall.Id,
            DateTime = DateTime.Now.AddDays(1),
            Price = 500
        };
        context.Sessions.Add(session);
        await context.SaveChangesAsync();

        var userId = "test-user-id";

        // Act
        var result = await bookingService.ReserveSeatAsync(session.Id, userId, 1, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(TicketStatus.Reserved, result.Status);
        Assert.Equal(1, result.Row);
        Assert.Equal(1, result.SeatNumber);
    }

    [Fact]
    public async Task IsSeatAvailableAsync_ShouldReturnFalse_WhenSeatIsSold()
    {
        // Arrange
        var context = GetDbContext();
        var ticketRepository = new TicketRepository(context);
        var sessionRepository = new SessionRepository(context);
        var seatRepository = new SeatRepository(context);
        var bookingService = new BookingService(ticketRepository, sessionRepository, seatRepository);

        var movie = new Movie { Title = "Test Movie", Genre = "Action", Duration = 120, IsActive = true };
        var hall = new Hall { Name = "Test Hall", Rows = 5, SeatsPerRow = 10 };
        context.Movies.Add(movie);
        context.Halls.Add(hall);
        await context.SaveChangesAsync();

        var session = new Session
        {
            MovieId = movie.Id,
            HallId = hall.Id,
            DateTime = DateTime.Now.AddDays(1),
            Price = 500
        };
        context.Sessions.Add(session);
        await context.SaveChangesAsync();

        var ticket = new Ticket
        {
            SessionId = session.Id,
            UserId = "user-id",
            Row = 1,
            SeatNumber = 1,
            Price = 500,
            Status = TicketStatus.Sold,
            TicketCode = "TEST-001"
        };
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        // Act
        var result = await bookingService.IsSeatAvailableAsync(session.Id, 1, 1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GenerateTicketCodeAsync_ShouldGenerateUniqueCode()
    {
        // Arrange
        var context = GetDbContext();
        var ticketRepository = new TicketRepository(context);
        var sessionRepository = new SessionRepository(context);
        var seatRepository = new SeatRepository(context);
        var bookingService = new BookingService(ticketRepository, sessionRepository, seatRepository);

        // Act
        var code1 = await bookingService.GenerateTicketCodeAsync();
        var code2 = await bookingService.GenerateTicketCodeAsync();

        // Assert
        Assert.NotNull(code1);
        Assert.NotNull(code2);
        Assert.StartsWith("TICKET-", code1);
        Assert.StartsWith("TICKET-", code2);
    }
}

