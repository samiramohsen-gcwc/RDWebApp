using System.Collections.Generic;
using Template.Authorization.Users.Importing.Dto;
using App.Dependency;

namespace Template.Authorization.Users.Importing
{
    public interface IUserListExcelDataReader: ITransientDependency
    {
        List<ImportUserDto> GetUsersFromExcel(byte[] fileBytes);
    }
}
