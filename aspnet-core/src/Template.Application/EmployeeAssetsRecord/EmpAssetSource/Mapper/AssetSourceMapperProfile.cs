using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Template.EmployeeAssetsRecord.EmpAssetSource.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetSource.Mapper
{
    public class AssetSourceMapperProfile : Profile
    {
        public AssetSourceMapperProfile()
        {
            CreateMap<AssetSource, AssetSourceDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();

            CreateMap<AssetSource, CreateOrUpdateAssetSourceDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}
