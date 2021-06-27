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
                        L("DocumentName"),
                        L("DocumentFreeStyle"),
                        L("FilePath"),
                        L("RecordLocation"),
                        L("Retention"),
                        L("MediaTypeId"),
                        (L("DisposalMethod")) + L("DisposalMethodName"),
                        (L("DocumentType")) + L("DocumentTypeName"),
                        (L("DocumentCategory")) + L("DocumentCategoryName"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, documentManagements,
                        _ => _.DocumentManagement.DocumentName,
                        _ => _.DocumentManagement.DocumentFreeStyle,
                        _ => _.DocumentManagement.FilePath,
                        _ => _.DocumentManagement.RecordLocation,
                        _ => _timeZoneConverter.Convert(_.DocumentManagement.Retention, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.DocumentManagement.MediaTypeId,
                        _ => _.DisposalMethodDisposalMethodName,
                        _ => _.DocumentTypeDocumentTypeName,
                        _ => _.DocumentCategoryDocumentCategoryName,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.UserName,
                        _ => _.UserName2
                        );

					
					for (var i = 1; i <= documentManagements.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[5], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(5);
                });
        }
    }
}
