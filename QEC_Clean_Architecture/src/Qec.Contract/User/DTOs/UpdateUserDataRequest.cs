namespace Qec.Contract.User.DTOs;
public record UpdateUserDataRequest(
    string Name,
    string Email,
    string? NewPassword,
    string PhoneNumber
);