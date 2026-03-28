using AutoMapper;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Product;

namespace SwiftCart.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<GetProduct, Product>().ReverseMap();
            CreateMap<UpdateProduct, Product>().ReverseMap();
            CreateMap<CreateProduct, Product>().ReverseMap();
            CreateMap<SpecificationsDto, Specifications>().ReverseMap();


            CreateMap<GetCategory, Category>().ReverseMap();
            CreateMap<UpdateCategory, Category>().ReverseMap();
            CreateMap<CreateCategory, Category>().ReverseMap();
        }
    }
}
