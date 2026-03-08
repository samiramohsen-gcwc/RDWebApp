using System;
using System.Collections.Generic;
using System.Linq;
using App.Collections.Extensions;
using App.Runtime.Session;
using App.Timing.Timezone;
using Template.Authorization.Users.Dto;
using Template.Authorization.Users.Exporting;
using Template.DataExporting.Excel.NPOI;
using Template.Dto;
using Template.Storage;
using NPOI.SS.UserModel;

namespace Template.Authorization.Users.Exporting
{
    public class UserListExcelExporter : NpoiExcelExporterBase, IUserListExcelExporter
    {
        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAppSession _appSession;

        public UserListExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAppSession appSession,
            ITempFileCacheManager tempFileCacheManager)
            : base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _appSession = appSession;
        }

        public FileDto ExportToFile(List<UserListDto> userListDtos)
        {
            return CreateExcelPackage(
                "UserList.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.CreateSheet(L("Users"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Surname"),
                        L("UserName"),
                        L("PhoneNumber"),
                        L("EmailAddress"),
                        L("EmailConfirm"),
                        L("Roles"),
                        L("Active"),
                        L("CreationTime")
                        );

                    AddObjects(
                        sheet, userListDtos,
                        _ => _.Name,
                        _ => _.Surname,
                        _ => _.UserName,
                        _ => _.PhoneNumber,
                        _ => _.EmailAddress,
                        _ => _.IsEmailConfirmed,
                        _ => _.Roles.Select(r => r.RoleName).JoinAsString(", "),
                        _ => _.IsActive,
                        _ => _timeZoneConverter.Convert(_.CreationTime, _appSession.TenantId, _appSession.GetUserId())
                        );
                    
                    for (var i = 1; i <= userListDtos.Count; i++)
                    {
                        //Formatting cells
                        SetCellDataFormat(sheet.GetRow(i).Cells[8], "yyyy-mm-dd");
                    }
                    
                    for (var i = 0; i < 9; i++)
                    {
                        sheet.AutoSizeColumn(i);
                    }
                });
        }
    }
}
