using Microsoft.EntityFrameworkCore;
using Salary360.Application.Auth.Dtos;
using Salary360.Domain.Entities;
using Salary360.Infrastructure.Persistence;

namespace Salary360.Infrastructure.Identity;

public sealed class UserAddressStore(AppDbContext dbContext)
{
    public Task<UserAddress?> FindAsync(Guid userId, CancellationToken cancellationToken)
        => dbContext.UserAddresses
            .AsNoTracking()
            .FirstOrDefaultAsync(address => address.UserId == userId, cancellationToken);

    public async Task<UserAddress?> SaveAsync(
        Guid userId, UserAddressDto? dto, CancellationToken cancellationToken)
    {
        var existing = await dbContext.UserAddresses
            .FirstOrDefaultAsync(address => address.UserId == userId, cancellationToken);

        if (dto is null)
        {
            if (existing is not null)
            {
                dbContext.UserAddresses.Remove(existing);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return null;
        }

        if (existing is null)
        {
            existing = new UserAddress(
                userId, dto.PostalCode, dto.Street, dto.Number, dto.Complement,
                dto.Neighborhood, dto.City, dto.State, dto.Country);
            dbContext.UserAddresses.Add(existing);
        }
        else
        {
            existing.Update(
                dto.PostalCode, dto.Street, dto.Number, dto.Complement,
                dto.Neighborhood, dto.City, dto.State, dto.Country);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<Dictionary<Guid, UserAddress>> GetByUserIdsAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
            return [];

        return await dbContext.UserAddresses
            .AsNoTracking()
            .Where(address => userIds.Contains(address.UserId))
            .ToDictionaryAsync(address => address.UserId, cancellationToken);
    }
}
