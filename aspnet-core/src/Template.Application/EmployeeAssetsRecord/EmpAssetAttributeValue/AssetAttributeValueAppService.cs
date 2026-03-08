using App.Application.Services.Dto;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAssetAttributeValue;
using Template.EmployeeAssetsRecord.EmpAssetAttributeValue.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttributeValueValue
{
    public class AssetAttributeValueAppService : TemplateAppServiceBase, IAssetAttributeValueAppService
    {
        private readonly IRepository<AssetAttributeValue, Guid> _AssetAttributeValueRepository;

        public AssetAttributeValueAppService(IRepository<AssetAttributeValue, Guid> AssetAttributeValueRepository)
        {
            _AssetAttributeValueRepository = AssetAttributeValueRepository;
        }
        public async Task<CreateOrUpdateAssetAttributeValueDto> CreateOrEdit(CreateOrUpdateAssetAttributeValueDto input)
        {
            if (input.Id == null)
            {
                return await Create(input);
            }
            else
            {
                return await Update(input);
            }
        }

        private async Task<CreateOrUpdateAssetAttributeValueDto> Create(CreateOrUpdateAssetAttributeValueDto input)
        {
            var assetAttributeValues = await _AssetAttributeValueRepository.GetAll().ToListAsync();
            var attValueExist = assetAttributeValues.Any(a => a.AssetId == input.AssetId && a.AttributeId == input.AssetAttributeId);

            if (attValueExist)
            {
                throw new UserFriendlyException(L("AssetAttributeValueAlreadyExist"));
            }

            var emp = ObjectMapper.Map<AssetAttributeValue>(input);

            await _AssetAttributeValueRepository.InsertAsync(emp);
            input.Id = emp.Id;

            return input;
        }
        private async Task<CreateOrUpdateAssetAttributeValueDto> Update(CreateOrUpdateAssetAttributeValueDto input)
        {
            bool assAttributeValueNameExist = false;
            var assetAttributeValues = await _AssetAttributeValueRepository.GetAll().ToListAsync();
            var oldItem = assetAttributeValues.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                assAttributeValueNameExist = assetAttributeValues.Any(a => a.AssetId == input.AssetId && a.AttributeId == input.AssetAttributeId && (a.Id != oldItem.Id));

            if (assAttributeValueNameExist)
            {
                throw new UserFriendlyException(L("AssetAttributeValueNameAlreadyExist"));
            }

            var cat = ObjectMapper.Map<AssetAttributeValue>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasAttributeValueValues(input))
                throw new UserFriendlyException(L("AttributeValueHasRelatedAttributeValueValue"));

            await _AssetAttributeValueRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<AssetAttributeValueDto>> GetAssetAttributeValues(GetAssetAttributeValueInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _AssetAttributeValueRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.AttributeValue.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(AttributeValueof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<AssetAttributeValueDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<AssetAttributeValueDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateAssetAttributeValueDto> GetForEdit(EntityDto<Guid> input)
        {
            var Category = await _AssetAttributeValueRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Category == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateAssetAttributeValueDto>(Category);
        }

        private async Task<bool> HasAttributeValueValues(EntityDto<Guid> input)
        {
            var AttributeValueValueFound = await _AssetAttributeValueRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.Id == input.Id)
                .FirstOrDefaultAsync();

            if (AttributeValueValueFound == null)
                return false;
            else
                return true;
        }

        public async Task<string> GetNameById(Guid id)
        {
            string name = _AssetAttributeValueRepository.GetAsync(id).Result.AttributeValue;
            return name;
        }
    }
}
