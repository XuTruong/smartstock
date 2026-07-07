using AutoMapper;
using BusinessObjects.Product;
using SmartStockWebAPI.DTOs.Product;
using SmartStockWebAPI.DTOs.Product.Request;
using BusinessObjects.Product.Enums;

namespace SmartStockWebAPI.Mappers
{
    public class ProductMapper : Profile
    {
        public ProductMapper()
        {
            // Product Mappings
            CreateMap<ProductCreateDTO, Product>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => ProductStatus.ACTIVE));
            CreateMap<ProductUpdateDTO, Product>()
                .ForMember(dest => dest.Status, opt => opt.Condition(src => src.Status.HasValue))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (ProductStatus)src.Status.Value));
            
            CreateMap<Product, ProductResponseDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.CategoryName : string.Empty))
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand != null ? src.Brand.BrandName : string.Empty))
                .ForMember(dest => dest.BaseUnitName, opt => opt.MapFrom(src => src.BaseUnit != null ? src.BaseUnit.UnitName : string.Empty))
                .ForMember(dest => dest.BaseUnitSymbol, opt => opt.MapFrom(src => src.BaseUnit != null ? src.BaseUnit.Symbol : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status))
                .ForMember(dest => dest.ProductVariants, opt => opt.MapFrom(src => src.ProductVariants));

            // ProductVariant Mappings
            CreateMap<ProductVariantCreateDTO, ProductVariant>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (ProductVariantStatus)src.Status));
            CreateMap<ProductVariantUpdateDTO, ProductVariant>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (ProductVariantStatus)src.Status));
            CreateMap<ProductVariant, ProductVariantResponseDTO>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));

            // Unit Mappings
            CreateMap<UnitCreateDTO, Unit>();
            CreateMap<UnitUpdateDTO, Unit>();
            CreateMap<Unit, UnitResponseDTO>();

            // ProductUnit (Conversions) Mappings
            CreateMap<ProductUnitCreateDTO, ProductUnit>();
            CreateMap<ProductUnitUpdateDTO, ProductUnit>();
            CreateMap<ProductUnit, ProductUnitResponseDTO>()
                .ForMember(dest => dest.UnitName, opt => opt.MapFrom(src => src.Unit != null ? src.Unit.UnitName : string.Empty))
                .ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Unit != null ? src.Unit.Symbol : string.Empty));
        }
    }
}
