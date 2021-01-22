using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CalibrationManagement.Exporting
{
    public class AssetTypesExcelExporter : NpoiExcelExporterBase, IAssetTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AssetTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAssetTypeForViewDto> assetTypes)
        {
            return CreateExcelPackage(
                "AssetTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AssetTypes"));

                    AddHeader(
                        sheet,
                        L("AssetTypeName")
                        );

                    AddObjects(
                        sheet, 2, assetTypes,
                        _ => _.AssetType.AssetTypeName
                        );

					
					
                });
        }
    }
}
