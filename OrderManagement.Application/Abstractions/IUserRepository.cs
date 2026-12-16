using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
