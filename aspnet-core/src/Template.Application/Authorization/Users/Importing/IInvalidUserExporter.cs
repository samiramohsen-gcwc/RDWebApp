using System.Collections.Generic;
using Template.Authorization.Users.Importing.Dto;
using Template.Dto;

namespace Template.Authorization.Users.Importing
{
    public interface IInvalidUserExporter
    {
        FileDto ExportToFile(List<ImportUserDto> userListDtos);
    }
}
