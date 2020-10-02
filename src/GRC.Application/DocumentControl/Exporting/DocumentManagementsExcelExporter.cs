using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class DocumentManagementsExcelExporter : NpoiExcelExporterBase, IDocumentManagementsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DocumentManagementsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDocumentManagementForViewDto> documentManagements)
        {
            return CreateExcelPackage(
                "DocumentManagements.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("DocumentManagements"));

                    AddHeader(
                        sheet,
                        L("DocumentTypeId"),
                        L("DocumentName"),
                        L("DocumentCategoryId"),
                        L("DepartmentId"),
                        L("Author"),
                        L("Reviewer"),
                        L("Approver"),
                        L("DocumentFreeStyle"),
                        L("FilePath"),
                        L("RecordLocation"),
                        L("Retention"),
                        L("MediaTypeId")
                        );

                    AddObjects(
                        sheet, 2, documentManagements,
                        _ => _.DocumentManagement.DocumentTypeId,
                        _ => _.DocumentManagement.DocumentName,
                        _ => _.DocumentManagement.DocumentCategoryId,
                        _ => _.DocumentManagement.DepartmentId,
                        _ => _.DocumentManagement.Author,
                        _ => _.DocumentManagement.Reviewer,
                        _ => _.DocumentManagement.Approver,
                        _ => _.DocumentManagement.DocumentFreeStyle,
                        _ => _.DocumentManagement.FilePath,
                        _ => _.DocumentManagement.RecordLocation,
                        _ => _timeZoneConverter.Convert(_.DocumentManagement.Retention, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.DocumentManagement.MediaTypeId
                        );

					
					for (var i = 1; i <= documentManagements.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[11], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(11);
                });
        }
    }
}
