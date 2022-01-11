using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inpection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inpection.Exporting
{
    public class CurrenciesExcelExporter : NpoiExcelExporterBase, ICurrenciesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CurrenciesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCurrencyForViewDto> currencies)
        {
            return CreateExcelPackage(
                "Currencies.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Currencies"));

                    AddHeader(
                        sheet,
                        L("Country"),
                        L("CurrencyName"),
                        L("Code"),
                        L("Symbol")
                        );

                    AddObjects(
                        sheet, 2, currencies,
                        _ => _.Currency.Country,
                        _ => _.Currency.CurrencyName,
                        _ => _.Currency.Code,
                        _ => _.Currency.Symbol
                        );

					
					
                });
        }
    }
}
