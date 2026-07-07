using AutoMapper;
using BusinessObjects.Stock;
using SmartStockWebAPI.DTOs.Stock.Response;

namespace SmartStockWebAPI.Mappers
{
    public class StockMapperProfile : Profile
    {
        public StockMapperProfile()
        {
            CreateMap<StockMovement, StockMovementResponseDTO>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductVariant != null && src.ProductVariant.Product != null ? src.ProductVariant.Product.ProductName : string.Empty))
                .ForMember(dest => dest.SKU, opt => opt.MapFrom(src => src.ProductVariant != null ? src.ProductVariant.SKU : string.Empty))
                .ForMember(dest => dest.BatchNumber, opt => opt.MapFrom(src => src.Batch != null ? src.Batch.BatchNumber : string.Empty))
                .ForMember(dest => dest.SerialNumber, opt => opt.MapFrom(src => src.Serial != null ? src.Serial.SerialNumber : string.Empty))
                .ForMember(dest => dest.FromLocationName, opt => opt.MapFrom(src => src.FromStorageLocation != null ? src.FromStorageLocation.LocationCode : string.Empty))
                .ForMember(dest => dest.ToLocationName, opt => opt.MapFrom(src => src.ToStorageLocation != null ? src.ToStorageLocation.LocationCode : string.Empty))
                .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.FullName : string.Empty));

            CreateMap<Batch, BatchResponseDTO>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductVariant != null && src.ProductVariant.Product != null ? src.ProductVariant.Product.ProductName : string.Empty))
                .ForMember(dest => dest.SKU, opt => opt.MapFrom(src => src.ProductVariant != null ? src.ProductVariant.SKU : string.Empty))
                .ForMember(dest => dest.ReceiptCode, opt => opt.MapFrom(src => src.GoodsReceiptDetail != null && src.GoodsReceiptDetail.GoodsReceipt != null ? src.GoodsReceiptDetail.GoodsReceipt.ReceiptCode : string.Empty));

            CreateMap<Serial, SerialResponseDTO>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductVariant != null && src.ProductVariant.Product != null ? src.ProductVariant.Product.ProductName : string.Empty))
                .ForMember(dest => dest.SKU, opt => opt.MapFrom(src => src.ProductVariant != null ? src.ProductVariant.SKU : string.Empty))
                .ForMember(dest => dest.BatchNumber, opt => opt.MapFrom(src => src.Batch != null ? src.Batch.BatchNumber : string.Empty))
                .ForMember(dest => dest.LocationCode, opt => opt.MapFrom(src => src.Location != null ? src.Location.LocationCode : string.Empty));
        }
    }
}
