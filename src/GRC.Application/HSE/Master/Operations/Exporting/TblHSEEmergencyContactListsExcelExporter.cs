using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyContactListsExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyContactListsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyContactListsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyContactListForViewDto> tblHSEEmergencyContactLists)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyContactLists.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyContactLists"));

                    AddHeader(
                        sheet,
                        L("EmergencyContactListName"),
                        L("ContactNumber"),
                        (L("TblHSEEmergencyType")) + L("EmergencyTypeName"),
                        (L("TblHSEEmergencyContactCategory")) + L("EmergencyContactCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyContactLists,
                        _ => _.TblHSEEmergencyContactList.EmergencyContactListName,
                        _ => _.TblHSEEmergencyContactList.ContactNumber,
                        _ => _.TblHSEEmergencyTypeEmergencyTypeName,
                        _ => _.TblHSEEmergencyContactCategoryEmergencyContactCategoryName
                        );

					
					
                });
        }
    }
}
