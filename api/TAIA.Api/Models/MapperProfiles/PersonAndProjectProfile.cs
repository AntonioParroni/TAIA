using AutoMapper;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Api.Models.MapperProfiles
{
    public class PersonAndProjectProfile : Profile
    {
        public PersonAndProjectProfile (){
            CreateMap<PersonAndProjectModel, PersonAndProjectEntity>();
            CreateMap<PersonAndProjectEntity, PersonAndProjectModel>();
        }
    }
}