using AutoMapper;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Api.Models.MapperProfiles
{
    public class CustomerRateCardProfile : Profile
    {
        public CustomerRateCardProfile(){
            CreateMap<CustomerRateCardModel, CustomerRateCardEntity>();
            CreateMap<CustomerRateCardEntity, CustomerRateCardModel>();
        }
    }
}