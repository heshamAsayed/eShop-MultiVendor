using AutoMapper;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<GetProduct, Product>().ReverseMap();
            CreateMap<UpdateProduct, Product>().ReverseMap();
            CreateMap<SpecificationsDto, Specifications>().ReverseMap();
            CreateMap<CreateProduct, Product>()
             .ForMember(dest => dest.Category, opt => opt.Ignore())
             .ConstructUsing(src => new Product(src.Name, src.Description, src.Price, src.Stock, null!, null!));


            CreateMap<GetCategory, Category>().ReverseMap();
            CreateMap<UpdateCategory, Category>().ReverseMap();
            CreateMap<CreateCategory, Category>().ReverseMap();
        }
    }
}
