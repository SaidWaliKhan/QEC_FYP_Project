namespace Qec.Application.Users.Student.DTOs;
public record VerifyOTPDto(
  int UserId,
  int OrganizationId,
  string Email,
  string Otp
);