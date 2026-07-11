using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Class.Query.GetAllClassesByOrganizationId;

public record GetAllClassesByOrganizationIdQuery(int OrganizationId) : IRequest<Result<List<ClassResponseDto>>>;