using Mapster;
using MapsterMapper;
using MediatR;
using Qec.Application.Class.Command.Create;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Course.Command.Create;

public class CreateCourseCommandHandler(IOrganizationRepository organizationRepository, ICourseRepository courseRepository, IUserRepository userRepository, IMapper mapper) : IRequestHandler<CreateCourseCommand, Result<CourseResponseDto>>
{
    public async Task<Result<CourseResponseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
        if (organization == null)
        {
            return Result<CourseResponseDto>.Error("Organization Not Found");
        }
        var faculty = await userRepository.GetFacultyByIdAsync(organization.Id, request.Dto.CreatedBy);
        if (faculty == null)
        {
            return Result<CourseResponseDto>.Error("Faculty Not Found");
        }


        var newCourse = new Domain.Entities.Course
        (
            request.Dto.OrganizationId,
            request.Dto.CourseTitle,
            request.Dto.Description,
            request.Dto.LectureHours,
            request.Dto.LabHours,
            request.Dto.IsElective,
            request.Dto.IsActive,
            request.Dto.CreatedBy
        );

        var res = await courseRepository.AddCourse(newCourse);

        await courseRepository.SaveCourseInTable();

        return Result<CourseResponseDto>.Ok(mapper.Map<CourseResponseDto>(res));

    }
}