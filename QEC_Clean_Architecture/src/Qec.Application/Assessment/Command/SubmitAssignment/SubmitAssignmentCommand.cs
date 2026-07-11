using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.SubmitAssignment;

public record SubmitAssignmentCommand
(
    SubmitAssignmentDto Dto

) : IRequest<Result<bool>>;