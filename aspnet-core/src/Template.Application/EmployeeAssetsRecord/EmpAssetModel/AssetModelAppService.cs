using App.Application.Services.Dto;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using AutoMapper.Internal.Mappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Collections.Extensions;
using System.Linq.Dynamic.Core;
using Template.EmployeeAssetsRecord.EmpAssetModel.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetModel
{
    public class AssetModelAppService : TemplateAppServiceBase, IAssetModelAppService
    {
        private readonly IRepository<AssetModel, Guid> _AssetModelRepository;

        public AssetModelAppService(IRepository<AssetModel, Guid> AssetModelRepository)
        {
            _AssetModelRepository = AssetModelRepository;
        }
        public async Task<CreateOrUpdateAssetModelDto> CreateOrEdit(CreateOrUpdateAssetModelDto input)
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

        private async Task<CreateOrUpdateAssetModelDto> Create(CreateOrUpdateAssetModelDto input)
        {
            var assetModels = await _AssetModelRepository.GetAll().ToListAsync();
            var empNameExist = assetModels.Any(a => a.Name == input.Name);

            if (empNameExist)
            {
                throw new UserFriendlyException(L("AssetModelAlreadyExist"));
            }

            var emp = ObjectMapper.Map<AssetModel>(input);

            await _AssetModelRepository.InsertAsync(emp);
            input.Id = emp.Id;

            return input;
        }
        private async Task<CreateOrUpdateAssetModelDto> Update(CreateOrUpdateAssetModelDto input)
        {
            bool assModelNameExist = false;
            var assetModels = await _AssetModelRepository.GetAll().ToListAsync();
            var oldItem = assetModels.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                assModelNameExist = assetModels.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (assModelNameExist)
            {
                throw new UserFriendlyException(L("AssetModelNameAlreadyExist"));
            }

            var cat = ObjectMapper.Map<AssetModel>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            //if (await HasFields(input))
            //    throw new UserFriendlyException(L("CategoryHasRelatedFields"));

            await _AssetModelRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<AssetModelDto>> GetAssetModels(GetAssetModelInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _AssetModelRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
            //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<AssetModelDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<AssetModelDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateAssetModelDto> GetForEdit(EntityDto<Guid> input)
        {
            var Category = await _AssetModelRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Category == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateAssetModelDto>(Category);
        }

        //private async Task<bool> HasFields(EntityDto<Guid> input)
        //{
        //        var FieldFound;

        //    if (FieldFound == null)
        //        return false;
        //    else
        //        return true;
        //}

        public async Task<string> GetNameById(Guid id)
        {
            string name = _AssetModelRepository.GetAsync(id).Result.Name;
            return name;
        }
    }
}
