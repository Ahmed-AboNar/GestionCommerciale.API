using AutoMapper;
using GestionCommerciale.Application.DTOs;
using GestionCommerciale.Domain.Entities;

namespace GestionCommerciale.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ReverseMap();
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<Supplier, SupplierDto>().ReverseMap();
    }
}
