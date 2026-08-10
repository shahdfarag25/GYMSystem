using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.DAL.Data.DBContexts;
using GymManagmentSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDBContext _dbContext;
        private readonly Dictionary<string, object> _repositories = [];
        public UnitOfWork(GymDBContext dbContext,
            IMembershipRepository membershipRepository,
            ISessionRepository sessionRepository,
            IBookingRepository bookingRepository) 
        {
            _dbContext = dbContext;
            MembershipRepository = membershipRepository;
            SessionRepository = sessionRepository;
            BookingRepository = bookingRepository;
        }


        //Dictionary to get existing repo or create it for services
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var typeName= typeof(TEntity).Name;
            if (_repositories.TryGetValue(typeName, out object? value))
                return (IGenericRepository<TEntity>)value;
            else
            {
                var repo = new GenericRepository<TEntity>(_dbContext);
                _repositories[typeName] = repo;
                return repo;
            }
        }

        // savechanges to commit all pending opertions
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
            => await _dbContext.SaveChangesAsync(ct);


        // access to specific repos
        public IMembershipRepository MembershipRepository { get; }
        public ISessionRepository SessionRepository { get; }
        public IBookingRepository BookingRepository { get; }
    }
}
