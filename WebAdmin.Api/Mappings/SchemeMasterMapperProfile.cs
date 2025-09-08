using AutoMapper;
using WebAdmin.Entities;
using WebAdmin.ViewModels;

namespace WebAdmin.Api.Mappings
{
    public class SchemeMasterMappingProfile : Profile
    {
        public SchemeMasterMappingProfile()
        {

            CreateMap<SchemeMasterViewModel, SchemeMaster>()
                .ForMember(dest => dest.SchemeName, opt => opt.MapFrom(src => src.SchemeName))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            CreateMap<SchemeMasterEditViewModel, SchemeMaster>()
                .ForMember(dest => dest.SchemeName, opt => opt.MapFrom(src => src.SchemeName))
                .ForMember(dest => dest.SchemeID, opt => opt.MapFrom(src => src.SchemeID))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));
        }
    }
}
