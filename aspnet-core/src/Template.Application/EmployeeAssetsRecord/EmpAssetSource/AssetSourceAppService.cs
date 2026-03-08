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
using Template.EmployeeAssetsRecord.EmpAssetSource.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetSource
{
    public  class AssetSourceAppService  : TemplateAppServiceBase, IAssetSourceAppService
    {
        private readonly IRepository<AssetSource, Guid> _AssetSourceRepository;

    public AssetSourceAppService(IRepository<AssetSource, Guid> AssetSourceRepository)
    {
        _AssetSourceRepository = AssetSourceRepository;
    }
    public async Task<CreateOrUpdateAssetSourceDto> CreateOrEdit(CreateOrUpdateAssetSourceDto input)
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

    private async Task<CreateOrUpdateAssetSourceDto> Create(CreateOrUpdateAssetSourceDto input)
    {
        var assetSources = await _AssetSourceRepository.GetAll().ToListAsync();
        var empNameExist = assetSources.Any(a => a.Name == input.Name);

        if (empNameExist)
        {
            throw new UserFriendlyException(L("AssetSourceAlreadyExist"));
        }

        var emp = ObjectMapper.Map<AssetSource>(input);

        await _AssetSourceRepository.InsertAsync(emp);
        input.Id = emp.Id;

        return input;
    }
    private async Task<CreateOrUpdateAssetSourceDto> Update(CreateOrUpdateAssetSourceDto input)
    {
        bool assSourceNameExist = false;
        var assetSources = await _AssetSourceRepository.GetAll().ToListAsync();
        var oldItem = assetSources.FirstOrDefault((a => a.Id == input.Id));
        if (oldItem != null)
                assSourceNameExist = assetSources.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

        if (assSourceNameExist)
        {
            throw new UserFriendlyException(L("AssetSourceNameAlreadyExist"));
        }

        var cat = ObjectMapper.Map<AssetSource>(input);

        oldItem.Update(cat);
        return input;
    }

    public async Task Delete(EntityDto<Guid> input)
    {
        //if (await HasFields(input))
        //    throw new UserFriendlyException(L("CategoryHasRelatedFields"));

        await _AssetSourceRepository.DeleteAsync(input.Id);
    }

    public async Task<PagedResultDto<AssetSourceDto>> GetAssetSources(GetAssetSourceInput input)
    {
        var currentLanguage = CultureInfo.CurrentUICulture.Name;
        var filteredResult = _AssetSourceRepository.GetAllIncluding(x => x.CreatorUser)
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
        //a.NetworkCategory == (int)Enum.Parse(typeof(NetworkCategory), input.Filter));

        try
        {
            var defaultOrder = "creationTime desc";
            var order = input.Sorting ?? defaultOrder;

            var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
            var result = ObjectMapper.Map<List<AssetSourceDto>>(pagedAndFilteredResult);
            var totalCount = await filteredResult.CountAsync();
            return new PagedResultDto<AssetSourceDto>(totalCount, result);
        }
        catch
        {
            throw new UserFriendlyException("invalid");
        }
    }

    public async Task<CreateOrUpdateAssetSourceDto> GetForEdit(EntityDto<Guid> input)
    {
        var Category = await _AssetSourceRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
        if (Category == null)
            throw new UserFriendlyException("invalid id");
        return ObjectMapper.Map<CreateOrUpdateAssetSourceDto>(Category);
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
        string name = _AssetSourceRepository.GetAsync(id).Result.Name;
        return name;
    }
}
}
