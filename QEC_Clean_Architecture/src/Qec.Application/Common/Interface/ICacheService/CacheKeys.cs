namespace Qec.Application.Common.Interface.ICacheService;

public static class CacheKeys
{
    public static string Class(int orgId, int classId)
        => $"organization:{orgId}:class:{classId}";

    public static string OrganizationClasses(int orgId)
        => $"organization:{orgId}:classes";

    public static string FacultyClasses(int orgId, int facultyId)
    {
        return $"organization:{orgId}:faculty:{facultyId}:classes";
    }    
}