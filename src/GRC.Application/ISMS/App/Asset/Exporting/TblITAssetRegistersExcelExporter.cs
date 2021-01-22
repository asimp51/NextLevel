using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ISMS.App.Asset.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ISMS.App.Asset.Exporting
{
    public class TblITAssetRegistersExcelExporter : NpoiExcelExporterBase, ITblITAssetRegistersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblITAssetRegistersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblITAssetRegisterForViewDto> tblITAssetRegisters)
        {
            return CreateExcelPackage(
                "TblITAssetRegisters.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblITAssetRegisters"));

                    AddHeader(
                        sheet,
                        L("AssetName"),
                        L("AssetClassification"),
                        L("Confidentiality"),
                        L("Integrity"),
                        L("Availability"),
                        L("AssetValue"),
                        L("ModerateValue"),
                        (L("TblITAssetCategory")) + L("AssetCategory"),
                        (L("TblITAssetSubCategory")) + L("AssetSubCategoryName"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, tblITAssetRegisters,
                        _ => _.TblITAssetRegister.AssetName,
                        _ => _.TblITAssetRegister.AssetClassification,
                        _ => _.TblITAssetRegister.Confidentiality,
                        _ => _.TblITAssetRegister.Integrity,
                        _ => _.TblITAssetRegister.Availability,
                        _ => _.TblITAssetRegister.AssetValue,
                        _ => _.TblITAssetRegister.ModerateValue,
                        _ => _.TblITAssetCategoryAssetCategory,
                        _ => _.TblITAssetSubCategoryAssetSubCategoryName,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
