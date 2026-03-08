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
using Template.EmployeeAssetsRecord.EmpAssetAttribute;
using Template.EmployeeAssetsRecord.EmpAssetAttribute.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttribute
{
    public class AssetAttributeAppService : TemplateAppServiceBase, IAssetAttributeAppService
    {
        private readonly IRepository<AssetAttribute, Guid> _AssetAttributeRepository;
        private readonly IRepository<AssetAttributeValue, Guid> _AssetAttributeValueRepository;

        public AssetAttributeAppService(IRepository<AssetAttribute, Guid> AssetAttributeRepository,
            IRepository<AssetAttributeValue, Guid> AssetAttributeValueRepository)
        {
            _AssetAttributeRepository = AssetAttributeRepository;
            _AssetAttributeValueRepository = AssetAttributeValueRepository;
        }
        public async Task<CreateOrUpdateAssetAttributeDto> CreateOrEdit(CreateOrUpdateAssetAttributeDto input)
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

        private async Task<CreateOrUpdateAssetAttributeDto> Create(CreateOrUpdateAssetAttributeDto input)
        {
            var assetAttributes = await _AssetAttributeRepository.GetAll().ToListAsync();
            var empNameExist = assetAttributes.Any(a => a.Name == input.Name);

            if (empNameExist)
            {
                throw new UserFriendlyException(L("AssetAttributeAlreadyExist"));
            }

            var emp = ObjectMapper.Map<AssetAttribute>(input);

            await _AssetAttributeRepository.InsertAsync(emp);
            input.Id = emp.Id;

            return input;
        }
        private async Task<CreateOrUpdateAssetAttributeDto> Update(CreateOrUpdateAssetAttributeDto input)
        {
            bool assAttributeNameExist = false;
            var assetAttributes = await _AssetAttributeRepository.GetAll().ToListAsync();
            var oldItem = assetAttributes.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                assAttributeNameExist = assetAttributes.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (assAttributeNameExist)
            {
                throw new UserFriendlyException(L("AssetAttributeNameAlreadyExist"));
            }

            var cat = ObjectMapper.Map<AssetAttribute>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasAttributeValues(input))
                throw new UserFriendlyException(L("AttributeHasRelatedAttributeValue"));

            await _AssetAttributeRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<AssetAttributeDto>> GetAssetAttributes(GetAssetAttributeInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _AssetAttributeRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(Attributeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<AssetAttributeDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<AssetAttributeDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateAssetAttributeDto> GetForEdit(EntityDto<Guid> input)
        {
            var Category = await _AssetAttributeRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Category == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateAssetAttributeDto>(Category);
        }

        private async Task<bool> HasAttributeValues(EntityDto<Guid> input)
        {
            var AttributeValueFound = await _AssetAttributeValueRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.Id == input.Id)
                .FirstOrDefaultAsync();

            if (AttributeValueFound == null)
                return false;
            else
                return true;
        }

        public async Task<string> GetNameById(Guid id)
        {
            string name = _AssetAttributeRepository.GetAsync(id).Result.Name;
            return name;
        }
    }
}
