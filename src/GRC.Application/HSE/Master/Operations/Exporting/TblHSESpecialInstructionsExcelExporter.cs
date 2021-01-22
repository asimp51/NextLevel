using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSESpecialInstructionsExcelExporter : NpoiExcelExporterBase, ITblHSESpecialInstructionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSESpecialInstructionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSESpecialInstructionForViewDto> tblHSESpecialInstructions)
        {
            return CreateExcelPackage(
                "TblHSESpecialInstructions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSESpecialInstructions"));

                    AddHeader(
                        sheet,
                        L("SpecialInstructionName")
                        );

                    AddObjects(
                        sheet, 2, tblHSESpecialInstructions,
                        _ => _.TblHSESpecialInstruction.SpecialInstructionName
                        );

					
					
                });
        }
    }
}
