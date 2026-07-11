using Qec.Domain.Entities;

namespace Qec.Application.Common.Interface.Token;

public interface IJwtToken
{
    string GenerateToken(User user);
}