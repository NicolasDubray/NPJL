using Microsoft.EntityFrameworkCore;
using NPJL.Application.Interfaces;
using NPJL.Domain.Entities;
using NPJL.Infrastructure.Persistence;

namespace NPJL.Infrastructure.Repositories
{
    public class BookingRepository(ApplicationDbContext context)
        : Repository<Booking>(context), IBookingRepository
    {
        public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId)
            => await Context.Bookings
                .Include(b => b.ScheduledAssignments)
                .Where(b => b.CustomerId == customerId)
                .ToListAsync();

        public async Task<Booking?> GetByIdWithScheduledAssignmentsAsync(int id)
            => await Context.Bookings
                .Include(b => b.ScheduledAssignments)
                .FirstOrDefaultAsync(b => b.Id == id);

        public Task SaveChangesAsync()
            => Context.SaveChangesAsync();
    }
}