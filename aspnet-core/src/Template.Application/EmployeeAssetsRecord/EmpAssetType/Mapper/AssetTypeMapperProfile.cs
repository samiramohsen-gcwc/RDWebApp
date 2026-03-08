using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Template.EmployeeAssetsRecord.EmpAssetSource.Dto;
using Template.EmployeeAssetsRecord.EmpAssetType.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetType.Mapper
{
    public class AssetTypeMapperProfile : Profile
    {
        public AssetTypeMapperProfile()
        {
            CreateMap<AssetType, AssetTypeDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<AssetType, CreateOrUpdateAssetTypeDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}
