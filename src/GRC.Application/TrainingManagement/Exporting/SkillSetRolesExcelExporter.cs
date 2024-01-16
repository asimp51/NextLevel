using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class SkillSetRolesExcelExporter : NpoiExcelExporterBase, ISkillSetRolesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SkillSetRolesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetSkillSetRoleForViewDto> skillSetRoles)
        {
            return CreateExcelPackage(
                "SkillSetRoles.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("SkillSetRoles"));

                    AddHeader(
                        sheet,
                        (L("SkillSet")) + L("Title"),
                        (L("Role")) + L("Name"),
                        (L("LTDesignation")) + L("DesignationTitle"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, skillSetRoles,
                        _ => _.SkillSetTitle,
                        _ => _.RoleName,
                        _ => _.LTDesignationDesignationTitle,
                        _ => _.UserName
                        );

                });
        }
    }
}