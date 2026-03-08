using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAssetAttribute.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttribute
{
    public interface IAssetAttributeAppService : IApplicationService
    {
        Task<PagedResultDto<AssetAttributeDto>> GetAssetAttributes(GetAssetAttributeInput input);
        Task<CreateOrUpdateAssetAttributeDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateAssetAttributeDto> CreateOrEdit(CreateOrUpdateAssetAttributeDto input);
        Task Delete(EntityDto<Guid> input);
        Task<string> GetNameById(Guid id);
    }
}
