
using Qec.Domain.Entities;

namespace Qec.Domain.Repository.ICourseRepository;

public interface ICourseRepository
{
    Task<Course> AddCourse(Course course);
    Task<Course?> GetCourseById(int organizationId, int courseId);
    Task<List<Course>> GetAllCoursesByCreatorId(int organizationId, int createdById);
    Task<bool> DeleteCourse(int organizationId, int courseId);
    Task SaveCourseInTable();

}