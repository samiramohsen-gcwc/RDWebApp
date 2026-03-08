using System.Collections.Generic;
using Template.Authorization.Users.Dto;
using Template.Dto;

namespace Template.Authorization.Users.Exporting
{
    public interface IUserListExcelExporter
    {
        FileDto ExportToFile(List<UserListDto> userListDtos);
    }
}