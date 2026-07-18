using QecWebApp.UI.Models.OrganizationModel;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services;
public interface ISuperAdministrationApi
{
    Task<ApiResult<List<ResponseOrganizationModel>>> GetAllOrganizations();
    Task<ApiResult<bool>> RemoveOrganization(int OrganizationId);
}