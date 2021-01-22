using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEProposedControlTypesExcelExporter : NpoiExcelExporterBase, ITblHSEProposedControlTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEProposedControlTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEProposedControlTypeForViewDto> tblHSEProposedControlTypes)
        {
            return CreateExcelPackage(
                "TblHSEProposedControlTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEProposedControlTypes"));

                    AddHeader(
                        sheet,
                        L("ProposedControlTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEProposedControlTypes,
                        _ => _.TblHSEProposedControlType.ProposedControlTypeName
                        );

					
					
                });
        }
    }
}
