using Mapster;
using Qec.Application.Course.Command.Create;
using Qec.Application.Course.Command.Update;
using Qec.Contract.Course.DTOs;

namespace Qec.WebApi.Mapper.CourseMappingConfig;

public class CourseConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateCourseRequest, CreateCourseCommand>()
          .Map(des => des.Dto, src => src);
        config.NewConfig<UpdateCourseRequest, UpdateCourseCommand>()
          .Map(des => des.Dto, src => src);
    }
}