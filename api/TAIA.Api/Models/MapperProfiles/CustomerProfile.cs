using AutoMapper;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Api.Models.MapperProfiles
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile(){
            CreateMap<CustomerModel, CustomerEntity>();
            CreateMap<CustomerEntity, CustomerModel>();
        }
    }
}