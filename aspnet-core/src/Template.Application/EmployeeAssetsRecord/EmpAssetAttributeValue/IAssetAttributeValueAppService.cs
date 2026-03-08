using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAssetAttributeValue.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttributeValue
{
    public interface IAssetAttributeValueAppService : IApplicationService
    {
        Task<PagedResultDto<AssetAttributeValueDto>> GetAssetAttributeValues(GetAssetAttributeValueInput input);
        Task<CreateOrUpdateAssetAttributeValueDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateAssetAttributeValueDto> CreateOrEdit(CreateOrUpdateAssetAttributeValueDto input);
        Task Delete(EntityDto<Guid> input);
        Task<string> GetNameById(Guid id);
    }
}
