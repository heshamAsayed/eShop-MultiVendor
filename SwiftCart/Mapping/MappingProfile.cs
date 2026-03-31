using AutoMapper;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Models.Category;
using SwiftCart.Models.Product;

namespace SwiftCart.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<GetCategories, GetCategory>().ReverseMap();
            CreateMap<GetProducts, GetProduct>().ReverseMap();
            CreateMap<CreateProduct, AddProduct>().ReverseMap();
            CreateMap<CreateCategory, AddCategory>().ReverseMap();
        }
    }
}
