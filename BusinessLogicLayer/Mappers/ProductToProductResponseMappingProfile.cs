using AutoMapper;
using BusinessLogicLayer.DTO;
using CoreLayer.Entities;

namespace BusinessLogicLayer.Mappers;

public class ProductToProductResponseMappingProfile:Profile
{
    public ProductToProductResponseMappingProfile()
    {
        CreateMap<Product, ProductResponse>()
          .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.ID))
          .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
          .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
          .ForMember(dest => dest.QuantityInStock, opt => opt.MapFrom(src => src.QuantityInStock))
          .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));
    }
}
