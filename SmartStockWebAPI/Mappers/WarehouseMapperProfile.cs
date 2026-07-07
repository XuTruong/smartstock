using AutoMapper;
using BusinessObjects.Warehouse;
using BusinessObjects.Warehouse.Enums;
using BusinessObjects.Stock;
using SmartStockWebAPI.DTOs.Warehouse;

namespace SmartStockWebAPI.Mappers
{
    public class WarehouseMapperProfile : Profile
    {
        public WarehouseMapperProfile()
        {
            CreateMap<StorageLocationCreateDTO, StorageLocation>()
                .ForMember(dest => dest.LocationCode, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (StorageLocationStatus)src.Status));
            CreateMap<StorageLocationUpdateDTO, StorageLocation>()
                .ForMember(dest => dest.LocationCode, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (StorageLocationStatus)src.Status));

            CreateMap<StorageLocation, StorageLocationResponseDTO>()
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.WarehouseName : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));

            CreateMap<StorageLocation, StorageLocationDetailsDTO>()
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.WarehouseName : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status))
                .ForMember(dest => dest.StockBalances, opt => opt.Ignore()); // Map manually in controller/service to include nested products/batches

            CreateMap<StockBalance, StockBalanceResponseDTO>()
                .ForMember(dest => dest.VariantName, opt => opt.MapFrom(src => src.ProductVariant != null ? src.ProductVariant.VariantName : string.Empty))
                .ForMember(dest => dest.SKU, opt => opt.MapFrom(src => src.ProductVariant != null ? src.ProductVariant.SKU : string.Empty))
                .ForMember(dest => dest.Barcode, opt => opt.MapFrom(src => src.ProductVariant != null ? src.ProductVariant.Barcode : string.Empty))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => (src.ProductVariant != null && src.ProductVariant.Product != null) ? src.ProductVariant.Product.ProductName : string.Empty))
                .ForMember(dest => dest.BatchNumber, opt => opt.MapFrom(src => src.Batch != null ? src.Batch.BatchNumber : string.Empty))
                .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.Batch != null ? src.Batch.ExpiryDate : null))
                .ForMember(dest => dest.TrackingMethod, opt => opt.MapFrom(src => src.ProductVariant != null && src.ProductVariant.Product != null ? (int)src.ProductVariant.Product.TrackingMethod : 0));
        }
    }
}
