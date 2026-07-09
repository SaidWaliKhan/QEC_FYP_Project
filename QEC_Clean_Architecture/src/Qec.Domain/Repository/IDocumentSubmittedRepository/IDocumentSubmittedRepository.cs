
using Qec.Domain.Entities;

namespace Qec.Domain.Repository.IDocumentSubmittedRepository;

public interface IDocumentSubmittedRepository
{
    Task<DocumentSubmitted?> GetSubmittedDocument(int organizationId, int documentTemplateId, int submittedById);
    Task<List<DocumentSubmitted>> GetRejectedDocuments(int organizationId, int submittedById);
    Task SaveChangesInDocumentSubmitttedTable();
}