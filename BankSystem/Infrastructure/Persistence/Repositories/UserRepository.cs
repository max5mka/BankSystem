using Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Entities.Users;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Persistence.Mappers;

namespace Persistence.Repositories
{
    internal class UserRepository(
        DataContext dataContext,
        UserMapper mapper,
        IPhoneNumberHasher hasher) : IUserRepository
    {
        public async Task<User> AddAsync(User user, CancellationToken ct)
        {
            var entity = mapper.ToEntity(user);

            await dataContext
                .Users
                .AddAsync(entity, ct);

            return user;
        }

        public async Task<bool> ExistsAsync(PhoneNumber phoneNumber, CancellationToken ct)
        {
            var phoneNumberHash = hasher.ComputeHash(phoneNumber);

            return await dataContext
                .Users
                .AnyAsync(a => a.PhoneNumberHash == phoneNumberHash, ct);
        }

        public Task<IReadOnlyList<User>> GetAllAsync(int pageSize, int pageNumber, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<User?> GetByIdAsync(Guid userId, CancellationToken ct)
        {
            var entity = await dataContext
                .Users
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == userId, ct);

            return entity == null 
                ? null
                : mapper.ToDomain(entity);
        }

        public async Task<User?> GetByPhoneNumberAsync(PhoneNumber phoneNumber, CancellationToken ct)
        {
            var phoneNumberHash = hasher.ComputeHash(phoneNumber);

            var entity = await dataContext
                .Users
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.PhoneNumberHash == phoneNumberHash, ct);

            return entity == null
                ? null
                : mapper.ToDomain(entity);
        }
    }
}
