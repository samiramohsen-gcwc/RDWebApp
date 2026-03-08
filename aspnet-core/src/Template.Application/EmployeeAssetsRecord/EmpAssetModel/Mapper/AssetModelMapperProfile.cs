using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Template.EmployeeAssetsRecord.EmpAssetModel.Dto;
using Template.EmployeeAssetsRecord.EmpAssetType.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetModel.Mapper
{
    public class AssetModelMapperProfile : Profile
    {
        public AssetModelMapperProfile()
        {
            CreateMap<AssetModel, AssetModelDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name))
                .ForMember(m => m.AssetTypeId, opt => opt.MapFrom(input => input.AssetTyepId))
                .ForMember(m => m.AssetTypeName, opt => opt.MapFrom(input => input.AssetType.Name)).ReverseMap();

            CreateMap<AssetModel, CreateOrUpdateAssetModelDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name))
                .ForMember(m => m.AssetTypeId, opt => opt.MapFrom(input => input.AssetTyepId)).ReverseMap();
        }
    }
}
