using AutoMapper;
using Microsoft.Extensions.Logging;
using WebAdmin.Mappings;

namespace WebAdmin.Api.Mappings
{
    /// <summary>
    /// TODO:  Config mappings between BusinessObjects (Model)-> Entities (DAO) 
    /// NOTE: also can be used Abp.AutoMapper:
    ///   [AutoMap(typeof(Category))]
    ///   public class CategoryViewModel (OR public class CategoryDto : FullAuditedEntityDto<long>)
    /// </summary>
    public static class MappingConfig
    {
        public static MapperConfiguration InitializeAutoMapper(ILoggerFactory loggerFactory)
        {

            var config = new MapperConfiguration(cfg =>
            {
                // Mappings between Business and DB layer objects
                cfg.AddProfile(new MembershipMappingProfile());
                cfg.AddProfile(new SchemeMasterMappingProfile());
                cfg.AddProfile(new PlanMasterMappingProfile());
                cfg.AddProfile(new MembershipMappingProfile());

            }, loggerFactory);

            return config;
        }
    }
}