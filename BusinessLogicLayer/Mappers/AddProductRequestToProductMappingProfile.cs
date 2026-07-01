using AutoMapper;
using BusinessLogicLayer.DTO;
using CoreLayer.Entities;

namespace BusinessLogicLayer.Mappers;

public class AddProductRequestToProductMappingProfile :Profile
{
    public AddProductRequestToProductMappingProfile()
    {
        CreateMap<AddProductRequest, Product>()
            .ForMember(dest => dest.ID, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
            .ForMember(dest => dest.QuantityInStock, opt => opt.MapFrom(src => src.QuantityInStock))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));
    }
}
