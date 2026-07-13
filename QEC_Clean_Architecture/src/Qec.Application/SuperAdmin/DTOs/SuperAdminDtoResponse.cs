namespace Qec.Application.SuperAdmin.DTOs;
public record SuperAdminDtoResponse(
  int Id,
  string Name,
  string Email,
  string Role,
  string Token
);