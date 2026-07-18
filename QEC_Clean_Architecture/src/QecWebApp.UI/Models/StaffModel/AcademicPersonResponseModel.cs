
namespace QecWebApp.UI.Models.StaffModel;

public record AcademicPersonResponseModel(
  int Id,
  string Name,
  string Email,
  string Role,
  string EmployeeId,
  string Qualification,
  string PhoneNumber,
  string Gender
);