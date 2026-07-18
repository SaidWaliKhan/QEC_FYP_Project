using Qec.Contract.ClassRequest.DTOs;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.ClassRequestModel;
using QecWebApp.UI.Models.CourseModel;
using QecWebApp.UI.Models.EnrolledClassModel;
using QecWebApp.UI.Models.StaffModel;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IFacultyApi
{
    Task<ApiResult<AcademicPersonResponseModel>> GetFacultyById();
    Task<ApiResult<bool>> UpdateProfile(UpdateUserDataRequest request);
    Task<ApiResult<List<AcademicPersonResponseModel>>> GetAllFacultiesByOrgId();
    Task<ApiResult<List<AllRequestsForClassResponseModel>>> GetAllRequestForClass(int classId);
    Task<ApiResult<bool>> AcceptRequestForClass(AcceptClassRequest request);
    Task<ApiResult<bool>> RejectRequestForClass(int reqId);
    Task<ApiResult<bool>> AssignCourseToClass(AssignCourseToClassRequest request);
    Task<ApiResult<List<AssignedCourseToClassModel>>> GetAssignedCoursesToClass(int facultyId);
    Task<ApiResult<bool>> DeleteAssignedCourse(int assignmentId);
    Task<ApiResult<List<EnrolledStudentModel>>> GetEnrolledStudentInClass(int classId);

}