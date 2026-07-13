
using Qec.Domain.Enums.Gender;

namespace Qec.Application.Users.Common.DTOs;

public record CreateAcademicPersonRequest(
  int OrganizationId,
  string EmployeeId,
  string Name,
  string Email,
  string Password,
  string Qualification,
Gender Gender,
string PhoneNumber
);