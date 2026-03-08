using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAssetModel.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetModel
{
    public interface IAssetModelAppService : IApplicationService
    {
        Task<PagedResultDto<AssetModelDto>> GetAssetModels(GetAssetModelInput input);
        Task<CreateOrUpdateAssetModelDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateAssetModelDto> CreateOrEdit(CreateOrUpdateAssetModelDto input);
        Task Delete(EntityDto<Guid> input);
        Task<string> GetNameById(Guid id);
    }
}
