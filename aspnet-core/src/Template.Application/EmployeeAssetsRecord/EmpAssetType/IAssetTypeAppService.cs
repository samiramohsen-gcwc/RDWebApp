using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAssetType.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetType
{
    public interface IAssetTypeAppService : IApplicationService
    {
        Task<PagedResultDto<AssetTypeDto>> GetAssetTypes(GetAssetTypeInput input);
        Task<CreateOrUpdateAssetTypeDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateAssetTypeDto> CreateOrEdit(CreateOrUpdateAssetTypeDto input);
        Task Delete(EntityDto<Guid> input);
        Task<string> GetNameById(Guid id);
    }
}
