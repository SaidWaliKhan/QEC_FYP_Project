namespace Qec.Application.Users.Student.DTOs;
public record ResetPasswordDto(
int OrganizationId,
int UserId,
string NewPassword
);