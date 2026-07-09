namespace Qec.Contract.SuperAdmin.DTOs;
public record SuperAdminLoginRequest(
  string Email,
  string Password
  );