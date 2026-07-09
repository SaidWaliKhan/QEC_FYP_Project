namespace Qec.Contract.User.DTOs;
public record ForgetPasswordRequest(
int OrganizationId,
string Email
);