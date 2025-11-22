using AutoMapper;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Api.Models.MapperProfiles
{
    public class PositionProfile : Profile
    {
        public PositionProfile(){
            CreateMap<PositionModel, PositionEntity>();
            CreateMap<PositionEntity, PositionModel>();
        }
    }
}