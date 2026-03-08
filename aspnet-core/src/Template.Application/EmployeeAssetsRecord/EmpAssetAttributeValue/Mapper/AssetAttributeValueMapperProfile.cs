using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Template.EmployeeAssetsRecord.EmpAssetAttributeValue.Dto;
using Template.EmployeeAssetsRecord.EmpAssetModel.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttributeValue.Mapper
{
    public class AssetAttributeValueMapperProfile : Profile
    {
        public AssetAttributeValueMapperProfile()
        {
            CreateMap<AssetAttributeValue, AssetAttributeValueDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.AttributeValue, opt => opt.MapFrom(input => input.AttributeValue))
                .ForMember(m => m.AssetId, opt => opt.MapFrom(input => input.AssetId))
                .ForMember(m => m.AssetAttributeId, opt => opt.MapFrom(input => input.AttributeId))
                .ForMember(m => m.AssetAttributeName, opt => opt.MapFrom(input => input.AssetAttribute.Name)).ReverseMap();

            CreateMap<AssetAttributeValue, CreateOrUpdateAssetAttributeValueDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.AttributeValue, opt => opt.MapFrom(input => input.AttributeValue))
                .ForMember(m => m.AssetId, opt => opt.MapFrom(input => input.AssetId))
                .ForMember(m => m.AssetAttributeId, opt => opt.MapFrom(input => input.AttributeId)).ReverseMap();
        }
    }
}
