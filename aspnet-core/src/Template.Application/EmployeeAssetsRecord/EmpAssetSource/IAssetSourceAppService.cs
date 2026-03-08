using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAssetSource.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetSource
{
    internal interface IAssetSourceAppService : IApplicationService
    {
        Task<PagedResultDto<AssetSourceDto>> GetAssetSources(GetAssetSourceInput input);
        Task<CreateOrUpdateAssetSourceDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateAssetSourceDto> CreateOrEdit(CreateOrUpdateAssetSourceDto input);
        Task Delete(EntityDto<Guid> input);
        Task<string> GetNameById(Guid id);
    }
}
