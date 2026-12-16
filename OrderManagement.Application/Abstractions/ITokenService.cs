using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Abstractions;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}
