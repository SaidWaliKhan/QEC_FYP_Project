using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities;
using Qec.Domain.Repository.IAssignmentTemplateRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.AssignmenttemplateRepository;
public class AssignmentTemplateRepository(ApplicationDbContext db) : IAssignmentTemplateRepository
{
    public async Task<AssignmentTemplate?> GetAssignmentTemplate(int organizationId, int assignmentTemplateId)
    {
        return await db.AssignmentTemplates.Include(a => a.Assessment).FirstOrDefaultAsync(a => a.Id == assignmentTemplateId && a.Assessment.Class.OrganizationId == organizationId);
    }

    public async Task<List<AssignmentTemplate>> GetAssignmentTemplates(int organizationId, int classId)
    {
        return await db.AssignmentTemplates.Where(a => a.Assessment.ClassId == classId && a.Assessment.Class.OrganizationId == organizationId).Include(a => a.Assessment).ToListAsync();
    }
}