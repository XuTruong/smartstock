using AutoMapper;
using BusinessObjects.Issue;
using SmartStockWebAPI.DTOs.Issue;
using System.Linq;
using System.Collections.Generic;

namespace SmartStockWebAPI.Mappers
{
    public class IssueMapperProfile : Profile
    {
        public IssueMapperProfile()
        {
            // Create Mapping
            CreateMap<GoodsIssueCreateDTO, GoodsIssue>()
                .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Details));

            CreateMap<GoodsIssueDetail, GoodsIssueItemDTO>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.VariantID))
                .ForMember(dest => dest.LocationId, opt => opt.MapFrom(src => src.LocationID))
                .ForMember(dest => dest.UnitId, opt => opt.MapFrom(src => src.UnitID))
                .ForMember(dest => dest.BatchId, opt => opt.MapFrom(src => src.Allocations != null && src.Allocations.Any() ? src.Allocations.FirstOrDefault().BatchID : src.TempBatchID))
                .ForMember(dest => dest.SerialIds, opt => opt.MapFrom(src => src.Serials != null ? src.Serials.Select(s => s.SerialID).ToList() : new List<int>()))
                .ForMember(dest => dest.SerialCodes, opt => opt.MapFrom(src => src.TempSerialCodes != null ? src.TempSerialCodes : new List<string>()));

            CreateMap<GoodsIssueDetailCreateDTO, GoodsIssueDetail>()
                .ForMember(dest => dest.VariantID, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.LocationID, opt => opt.MapFrom(src => src.LocationId))
                .ForMember(dest => dest.UnitID, opt => opt.MapFrom(src => src.UnitId))
                .ForMember(dest => dest.TempBatchID, opt => opt.MapFrom(src => src.BatchId))
                .ForMember(dest => dest.Serials, opt => opt.MapFrom(src => 
                    src.SerialIds != null 
                    ? src.SerialIds.Select(sid => new IssueDetailSerial { SerialID = sid }).ToList() 
                    : new List<IssueDetailSerial>()))
                .ForMember(dest => dest.TempSerialCodes, opt => opt.MapFrom(src => src.SerialCodes));

            // Update Mapping
            CreateMap<GoodsIssueUpdateDTO, GoodsIssue>()
                .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Details));
        }
    }
}
