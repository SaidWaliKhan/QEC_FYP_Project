using Qec.Domain.Enums.Roles;
namespace Qec.Application.Users.Common.DTOs;
public record UpdateUserDataDto(
    string Name,
    string Email,
    string? NewPassword,
    string PhoneNumber
);