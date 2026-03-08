using App.Application.Services.Dto;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.Collections.Extensions;
using App.UI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Template.EmployeeAssetsRecord.EmpAssetType;
using Template.EmployeeAssetsRecord.EmpAssetType.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetType
{
    public class AssetTypeAppService : TemplateAppServiceBase, IAssetTypeAppService
    {
        private readonly IRepository<AssetType, Guid> _AssetTypeRepository;
        private readonly IRepository<AssetModel, Guid> _AssetModelRepository;

        public AssetTypeAppService(IRepository<AssetType, Guid> AssetTypeRepository,
            IRepository<AssetModel, Guid> AssetModelRepository)
        {
            _AssetTypeRepository = AssetTypeRepository;
            _AssetModelRepository = AssetModelRepository;
        }
        public async Task<CreateOrUpdateAssetTypeDto> CreateOrEdit(CreateOrUpdateAssetTypeDto input)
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

        private async Task<CreateOrUpdateAssetTypeDto> Create(CreateOrUpdateAssetTypeDto input)
        {
            var assetTypes = await _AssetTypeRepository.GetAll().ToListAsync();
            var empNameExist = assetTypes.Any(a => a.Name == input.Name);

            if (empNameExist)
            {
                throw new UserFriendlyException(L("AssetTypeAlreadyExist"));
            }

            var emp = ObjectMapper.Map<AssetType>(input);

            await _AssetTypeRepository.InsertAsync(emp);
            input.Id = emp.Id;

            return input;
        }
        private async Task<CreateOrUpdateAssetTypeDto> Update(CreateOrUpdateAssetTypeDto input)
        {
            bool assTypeNameExist = false;
            var assetTypes = await _AssetTypeRepository.GetAll().ToListAsync();
            var oldItem = assetTypes.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                assTypeNameExist = assetTypes.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (assTypeNameExist)
            {
                throw new UserFriendlyException(L("AssetTypeNameAlreadyExist"));
            }

            var cat = ObjectMapper.Map<AssetType>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasModels(input))
                throw new UserFriendlyException(L("TypeHasRelatedModels"));

            await _AssetTypeRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<AssetTypeDto>> GetAssetTypes(GetAssetTypeInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _AssetTypeRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<AssetTypeDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<AssetTypeDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateAssetTypeDto> GetForEdit(EntityDto<Guid> input)
        {
            var Category = await _AssetTypeRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Category == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateAssetTypeDto>(Category);
        }

        private async Task<bool> HasModels(EntityDto<Guid> input)
        {
            var ModelFound = await _AssetModelRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.Id == input.Id)
                .FirstOrDefaultAsync();

            if (ModelFound == null)
                return false;
            else
                return true;
        }

        public async Task<string> GetNameById(Guid id)
        {
            string name = _AssetTypeRepository.GetAsync(id).Result.Name;
            return name;
        }
    }
}
