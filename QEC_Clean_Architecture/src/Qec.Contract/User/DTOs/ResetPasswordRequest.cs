namespace Qec.Contract.User.DTOs;
public record ResetPasswordRequest(
int OrganizationId,
int UserId,
string NewPassword
);