using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.DAL.Data.DBContexts;
using GymManagmentSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class BookingRepository :GenericRepository<Booking>, IBookingRepository
    {
        private readonly GymDBContext _dbContext;
        
        public BookingRepository(GymDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Booking>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default)
            => _dbContext.Bookings.AsNoTracking().Include(b => b.Member).Where(b => b.SessionId == sessionId).ToListAsync(ct);
    }
}
