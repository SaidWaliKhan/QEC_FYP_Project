using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.StudentModel;
public class ForgetPasswordModel
{
    public int OrganizationId { get; set; }

    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}