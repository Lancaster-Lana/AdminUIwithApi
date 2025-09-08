using AutoMapper;
using WebAdmin.Entities;
using WebAdmin.ViewModels;

namespace WebAdmin.Mappings
{
    public class PlanMasterMappingProfile : Profile
    {
        public PlanMasterMappingProfile()
        {

            CreateMap<PlanMasterViewModel, PlanMaster>()
                .ForMember(dest => dest.PlanID, opt => opt.MapFrom(src => src.PlanID))
                .ForMember(dest => dest.SchemeID, opt => opt.MapFrom(src => src.SchemeID))
                .ForMember(dest => dest.PeriodID, opt => opt.MapFrom(src => src.PeriodID))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.PlanName))
                .ForMember(dest => dest.PlanAmount, opt => opt.MapFrom(src => src.PlanAmount))
                .ForMember(dest => dest.ServiceTax, opt => opt.MapFrom(src => src.ServiceTax))
                .ForMember(dest => dest.RecStatus, opt => opt.MapFrom(src => src.RecStatus));
        }
    }
}