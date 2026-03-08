using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Template.EmployeeAssetsRecord.EmpAssetAttribute.Dto;
using Template.EmployeeAssetsRecord.EmpAssetModel.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttribute.Mapper
{
    public class AssetAttributeMapperProfile : Profile
    {
        public AssetAttributeMapperProfile()
        {
            CreateMap<AssetAttribute, AssetAttributeDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<AssetModel, CreateOrUpdateAssetModelDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}
