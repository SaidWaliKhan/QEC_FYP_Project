using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.SuperAdmin.DTOs;

namespace Qec.Application.SuperAdmin.Query.LoginQuery;
public record SuperAdminLoginQuery(SuperAdminLoginDto Dto) : IRequest<Result<SuperAdminDtoResponse>>;