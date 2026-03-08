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
using Template.EmployeeAssetsRecord.EmpAsset.Dto;

namespace Template.EmployeeAssetsRecord.EmpAsset
{
    public class AssetAppService : TemplateAppServiceBase, IAssetAppService
    {
        private readonly IRepository<Asset, Guid> _AssetRepository;
        private readonly IRepository<AssetAttributeValue, Guid> _AssetAttributeValueRepository;

        public AssetAppService(IRepository<Asset, Guid> AssetRepository, IRepository<AssetAttributeValue, Guid> assetAttributeValueRepository)
        {
            _AssetRepository = AssetRepository;
            _AssetAttributeValueRepository = assetAttributeValueRepository;
        }
        public async Task<CreateOrUpdateAssetDto> CreateOrEdit(CreateOrUpdateAssetDto input)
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

        private async Task<CreateOrUpdateAssetDto> Create(CreateOrUpdateAssetDto input)
        {
            var assets = await _AssetRepository.GetAll().ToListAsync();
            var attValueExist = assets.Any(a => a.SerialNumber == input.SerialNumber);

            if (attValueExist)
            {
                throw new UserFriendlyException(L("AssetAlreadyExist"));
            }

            var emp = ObjectMapper.Map<Asset>(input);

            await _AssetRepository.InsertAsync(emp);
            input.Id = emp.Id;

            return input;
        }
        private async Task<CreateOrUpdateAssetDto> Update(CreateOrUpdateAssetDto input)
        {
            bool assNameExist = false;
            var assets = await _AssetRepository.GetAll().ToListAsync();
            var oldItem = assets.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                assNameExist = assets.Any(a => a.SerialNumber == input.SerialNumber && (a.Id != oldItem.Id));

            if (assNameExist)
            {
                throw new UserFriendlyException(L("AssetAlreadyExist"));
            }

            var cat = ObjectMapper.Map<Asset>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasValues(input))
                throw new UserFriendlyException(L("HasRelatedValue"));

            await _AssetRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<AssetDto>> GetAssets(GetAssetInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _AssetRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.SerialNumber.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(of(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<AssetDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<AssetDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateAssetDto> GetForEdit(EntityDto<Guid> input)
        {
            var Category = await _AssetRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Category == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateAssetDto>(Category);
        }

        private async Task<bool> HasValues(EntityDto<Guid> input)
        {
            var ValueFound = await _AssetAttributeValueRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.AssetId == input.Id)
                .FirstOrDefaultAsync();

            if (ValueFound == null)
                return false;
            else
                return true;
        }

        public async Task<string> GetNameById(Guid id)
        {
            string name = _AssetRepository.GetAsync(id).Result.SerialNumber;
            return name;
        }
    }
}
