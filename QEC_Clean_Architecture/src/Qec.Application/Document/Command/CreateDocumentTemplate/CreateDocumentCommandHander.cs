using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Document.Command.CreateDocumentTemplate;

public class CreateDocumentTemplateCommandHander(IUserRepository userRepository, IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository) : IRequestHandler<CreateDocumentTemplateCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(CreateDocumentTemplateCommand request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
        if (organization == null)
        {
            return Result<bool>.Error("organization not found");
        }

        var user = await userRepository.GetAdminByIdAsync(organization.Id, request.Dto.CreatedByUserId);
        if (user == null || user.Admin == null)
        {
            return Result<bool>.Error("organization not found");
        }

        var documentTemplate = new DocumentTemplate(organization.Id, request.Dto.DocumentTitle, request.Dto.Description, request.Dto.StartingDateTime, request.Dto.EndingDateTime, user.Admin.Id, request.Dto.Role);

        await documentTemplateRepository.CreateDocumentTemplate(documentTemplate);

        var keyWords = request.Dto.Keywords.Select(k => new DocumentTemplateKeyword(k.Keyword))
        .ToList();

        documentTemplate.AddKeywords(keyWords);
        await documentTemplateRepository.SaveChangesInDocumentTable();
        return Result<bool>.Ok(true);
    }
}