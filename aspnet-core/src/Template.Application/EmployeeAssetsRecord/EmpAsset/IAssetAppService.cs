using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAsset.Dto;
using Template.EmployeeAssetsRecord.EmpAssetAttributeValue.Dto;

namespace Template.EmployeeAssetsRecord.EmpAsset
{
    public interface IAssetAppService : IApplicationService
    {
        Task<PagedResultDto<AssetDto>> GetAssets(GetAssetInput input);
        Task<CreateOrUpdateAssetDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateAssetDto> CreateOrEdit(CreateOrUpdateAssetDto input);
        Task Delete(EntityDto<Guid> input);
        Task<string> GetNameById(Guid id);
    }
}
