using AutoMapper;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Models.Category;

namespace SwiftCart.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<GetCategories, GetCategory>().ReverseMap();
        }
    }
}
