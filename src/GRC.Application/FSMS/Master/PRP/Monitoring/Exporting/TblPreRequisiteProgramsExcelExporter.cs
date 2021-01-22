using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.PRP.Monitoring.Exporting
{
    public class TblPreRequisiteProgramsExcelExporter : NpoiExcelExporterBase, ITblPreRequisiteProgramsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblPreRequisiteProgramsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblPreRequisiteProgramForViewDto> tblPreRequisitePrograms)
        {
            return CreateExcelPackage(
                "TblPreRequisitePrograms.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblPreRequisitePrograms"));

                    AddHeader(
                        sheet,
                        L("NameofthePreRequisiteprogram")
                        );

                    AddObjects(
                        sheet, 2, tblPreRequisitePrograms,
                        _ => _.TblPreRequisiteProgram.NameofthePreRequisiteprogram
                        );

					
					
                });
        }
    }
}
