namespace Qec.Application.SuperAdmin.Command.DeleteOrganization;

using MediatR;
using Qec.Application.Common.Result;

public record DeleteOrganizationCommand(int OrganizationId) : IRequest<Result<bool>>;