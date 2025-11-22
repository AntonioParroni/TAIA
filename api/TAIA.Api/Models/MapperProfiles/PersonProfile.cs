using AutoMapper;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Api.Models.MapperProfiles
{
    public class PersonProfile : Profile
    {
        public PersonProfile(){
            CreateMap<PersonModel, PersonEntity>();
            CreateMap<PersonEntity, PersonModel>();
        }
    }
}