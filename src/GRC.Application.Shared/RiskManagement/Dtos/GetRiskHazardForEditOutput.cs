using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskHazardForEditOutput
    {
		public CreateOrEditRiskHazardDto RiskHazard { get; set; }
		public RiskHazardDto RiskHazardReport { get; set; }
        public List<EstimatedLossValueDto> ELVList { get; set; }

        public List<RiskTypeExampleDto> RiskTypeExample { get; set; }
        public List<ProjectRiskDto> ProjectRisk { get; set; }


        public List<CreateOrEditRiskHazardDto> RiskHazards { get; set; }
		public List<CreateOrEditRiskMitigationDto> RiskMitigation { get; set; }

		public string RiskImpactTitle { get; set;}
        public string Currency { get; set; }

        public string RiskTypeTitle { get; set;}

		public string RiskActivityActivity { get; set;}
        public long? OrganizationUnitId { get; set;}
        public List<SelectListItem> Currencies { get; set; }


        public GetRiskHazardForEditOutput()
        {
            Currencies = new List<SelectListItem> {
    new SelectListItem { Value = "1", Text = "AFN - Afghan Afghani - ؋" },
    new SelectListItem { Value = "2", Text = "ALL - Albanian Lek - Lek" },
    new SelectListItem { Value = "3", Text = "DZD - Algerian Dinar - دج" },
    new SelectListItem { Value = "4", Text = "AOA - Angolan Kwanza - Kz" },
    new SelectListItem { Value = "5", Text = "ARS - Argentine Peso - $" },
    new SelectListItem { Value = "6", Text = "AMD - Armenian Dram - ֏" },
    new SelectListItem { Value = "7", Text = "AWG - Aruban Florin - ƒ" },
    new SelectListItem { Value = "8", Text = "AUD - Australian Dollar - $" },
    new SelectListItem { Value = "9", Text = "AZN - Azerbaijani Manat - m" },
    new SelectListItem { Value = "10", Text = "BSD - Bahamian Dollar - B$" },
    new SelectListItem { Value = "11", Text = "BHD - Bahraini Dinar - .د.ب" },
    new SelectListItem { Value = "12", Text = "BDT - Bangladeshi Taka - ৳" },
    new SelectListItem { Value = "13", Text = "BBD - Barbadian Dollar - Bds$" },
    new SelectListItem { Value = "14", Text = "BYR - Belarusian Ruble - Br" },
    new SelectListItem { Value = "15", Text = "BEF - Belgian Franc - fr" },
    new SelectListItem { Value = "16", Text = "BZD - Belize Dollar - $" },
    new SelectListItem { Value = "17", Text = "BMD - Bermudan Dollar - $" },
    new SelectListItem { Value = "18", Text = "BTN - Bhutanese Ngultrum - Nu." },
    new SelectListItem { Value = "19", Text = "BTC - Bitcoin - ฿" },
    new SelectListItem { Value = "20", Text = "BOB - Bolivian Boliviano - Bs." },
    new SelectListItem { Value = "21", Text = "BAM - Bosnia-Herzegovina Convertible Mark - KM" },
    new SelectListItem { Value = "22", Text = "BWP - Botswanan Pula - P" },
    new SelectListItem { Value = "23", Text = "BRL - Brazilian Real - R$" },
    new SelectListItem { Value = "24", Text = "GBP - British Pound Sterling - £" },
    new SelectListItem { Value = "25", Text = "BND - Brunei Dollar - B$" },
    new SelectListItem { Value = "26", Text = "BGN - Bulgarian Lev - Лв." },
    new SelectListItem { Value = "27", Text = "BIF - Burundian Franc - FBu" },
    new SelectListItem { Value = "28", Text = "KHR - Cambodian Riel - KHR" },
    new SelectListItem { Value = "29", Text = "CAD - Canadian Dollar - $" },
    new SelectListItem { Value = "30", Text = "CVE - Cape Verdean Escudo - $" },
    new SelectListItem { Value = "31", Text = "KYD - Cayman Islands Dollar - $" },
    new SelectListItem { Value = "32", Text = "XOF - CFA Franc BCEAO - CFA" },
    new SelectListItem { Value = "33", Text = "XAF - CFA Franc BEAC - FCFA" },
    new SelectListItem { Value = "34", Text = "XPF - CFP Franc - ₣" },
    new SelectListItem { Value = "35", Text = "CLP - Chilean Peso - $" },
    new SelectListItem { Value = "36", Text = "CNY - Chinese Yuan - ¥" },
    new SelectListItem { Value = "37", Text = "COP - Colombian Peso - $" },
    new SelectListItem { Value = "38", Text = "KMF - Comorian Franc - CF" },
    new SelectListItem { Value = "39", Text = "CDF - Congolese Franc - FC" },
    new SelectListItem { Value = "40", Text = "CRC - Costa Rican Colón - ₡" },
    new SelectListItem { Value = "41", Text = "HRK - Croatian Kuna - kn" },
    new SelectListItem { Value = "42", Text = "CUC - Cuban Convertible Peso - $, CUC" },
    new SelectListItem { Value = "43", Text = "CZK - Czech Republic Koruna - Kč" },
    new SelectListItem { Value = "44", Text = "DKK - Danish Krone - Kr." },
    new SelectListItem { Value = "45", Text = "DJF - Djiboutian Franc - Fdj" },
    new SelectListItem { Value = "46", Text = "DOP - Dominican Peso - $" },
    new SelectListItem { Value = "47", Text = "XCD - East Caribbean Dollar - $" },
    new SelectListItem { Value = "48", Text = "EGP - Egyptian Pound - ج.م" },
    new SelectListItem { Value = "49", Text = "ERN - Eritrean Nakfa - Nfk" },
    new SelectListItem { Value = "50", Text = "EEK - Estonian Kroon - kr" },
    new SelectListItem { Value = "51", Text = "ETB - Ethiopian Birr - Nkf" },
    new SelectListItem { Value = "52", Text = "EUR - Euro - €" },
    new SelectListItem { Value = "53", Text = "FKP - Falkland Islands Pound - £" },
    new SelectListItem { Value = "54", Text = "FJD - Fijian Dollar - FJ$" },
    new SelectListItem { Value = "55", Text = "GMD - Gambian Dalasi - D" },
    new SelectListItem { Value = "56", Text = "GEL - Georgian Lari - ლ" },
    new SelectListItem { Value = "57", Text = "DEM - German Mark - DM" },
    new SelectListItem { Value = "58", Text = "GHS - Ghanaian Cedi - GH₵" },
    new SelectListItem { Value = "59", Text = "GIP - Gibraltar Pound - £" },
    new SelectListItem { Value = "60", Text = "GRD - Greek Drachma - ₯, Δρχ, Δρ" },
    new SelectListItem { Value = "61", Text = "GTQ - Guatemalan Quetzal - Q" },
    new SelectListItem { Value = "62", Text = "GNF - Guinean Franc - FG" },
    new SelectListItem { Value = "63", Text = "GYD - Guyanaese Dollar - $" },
    new SelectListItem { Value = "64", Text = "HTG - Haitian Gourde - G" },
    new SelectListItem { Value = "65", Text = "HNL - Honduran Lempira - L" },
    new SelectListItem { Value = "66", Text = "HKD - Hong Kong Dollar - $" },
    new SelectListItem { Value = "67", Text = "HUF - Hungarian Forint - Ft" },
    new SelectListItem { Value = "68", Text = "ISK - Icelandic Króna - kr" },
    new SelectListItem { Value = "69", Text = "INR - Indian Rupee - ₹" },
    new SelectListItem { Value = "70", Text = "IDR - Indonesian Rupiah - Rp" },
    new SelectListItem { Value = "71", Text = "IRR - Iranian Rial - ﷼" },
    new SelectListItem { Value = "72", Text = "IQD - Iraqi Dinar - د.ع" },
    new SelectListItem { Value = "73", Text = "ILS - Israeli New Sheqel - ₪" },
    new SelectListItem { Value = "74", Text = "ITL - Italian Lira - L,£" },
    new SelectListItem { Value = "75", Text = "JMD - Jamaican Dollar - J$" },
    new SelectListItem { Value = "76", Text = "JPY - Japanese Yen - ¥" },
    new SelectListItem { Value = "77", Text = "JOD - Jordanian Dinar - ا.د" },
    new SelectListItem { Value = "78", Text = "KZT - Kazakhstani Tenge - лв" },
    new SelectListItem { Value = "79", Text = "KES - Kenyan Shilling - KSh" },
    new SelectListItem { Value = "80", Text = "KWD - Kuwaiti Dinar - ك.د" },
    new SelectListItem { Value = "81", Text = "KGS - Kyrgystani Som - лв" },
    new SelectListItem { Value = "82", Text = "LAK - Laotian Kip - ₭" },
    new SelectListItem { Value = "83", Text = "LVL - Latvian Lats - Ls" },
    new SelectListItem { Value = "84", Text = "LBP - Lebanese Pound - £" },
    new SelectListItem { Value = "85", Text = "LSL - Lesotho Loti - L" },
    new SelectListItem { Value = "86", Text = "LRD - Liberian Dollar - $" },
    new SelectListItem { Value = "87", Text = "LYD - Libyan Dinar - د.ل" },
    new SelectListItem { Value = "88", Text = "LTL - Lithuanian Litas - Lt" },
    new SelectListItem { Value = "89", Text = "MOP - Macanese Pataca - $" },
    new SelectListItem { Value = "90", Text = "MKD - Macedonian Denar - ден" },
    new SelectListItem { Value = "91", Text = "MGA - Malagasy Ariary - Ar" },
    new SelectListItem { Value = "92", Text = "MWK - Malawian Kwacha - MK" },
    new SelectListItem { Value = "93", Text = "MYR - Malaysian Ringgit - RM" },
    new SelectListItem { Value = "94", Text = "MVR - Maldivian Rufiyaa - Rf" },
    new SelectListItem { Value = "95", Text = "MRO - Mauritanian Ouguiya - MRU" },
    new SelectListItem { Value = "96", Text = "MUR - Mauritian Rupee - ₨" },
    new SelectListItem { Value = "97", Text = "MXN - Mexican Peso - $" },
    new SelectListItem { Value = "98", Text = "MDL - Moldovan Leu - L" },
    new SelectListItem { Value = "99", Text = "MNT - Mongolian Tugrik - ₮" },
    new SelectListItem { Value = "100", Text = "MAD - Moroccan Dirham - MAD" },
    new SelectListItem { Value = "101", Text = "MZM - Mozambican Metical - MT" },
    new SelectListItem { Value = "102", Text = "MMK - Myanmar Kyat - K" },
    new SelectListItem { Value = "103", Text = "NAD - Namibian Dollar - $" },
    new SelectListItem { Value = "104", Text = "NPR - Nepalese Rupee - ₨" },
    new SelectListItem { Value = "105", Text = "ANG - Netherlands Antillean Guilder - ƒ" },
    new SelectListItem { Value = "106", Text = "TWD - New Taiwan Dollar - $" },
    new SelectListItem { Value = "107", Text = "NZD - New Zealand Dollar - $" },
    new SelectListItem { Value = "108", Text = "NIO - Nicaraguan Córdoba - C$" },
    new SelectListItem { Value = "109", Text = "NGN - Nigerian Naira - ₦" },
    new SelectListItem { Value = "110", Text = "KPW - North Korean Won - ₩" },
    new SelectListItem { Value = "111", Text = "NOK - Norwegian Krone - kr" },
    new SelectListItem { Value = "112", Text = "OMR - Omani Rial - .ع.ر" },
    new SelectListItem { Value = "113", Text = "PKR - Pakistani Rupee - ₨" },
    new SelectListItem { Value = "114", Text = "PAB - Panamanian Balboa - B/." },
    new SelectListItem { Value = "115", Text = "PGK - Papua New Guinean Kina - K" },
    new SelectListItem { Value = "116", Text = "PYG - Paraguayan Guarani - ₲" },
    new SelectListItem { Value = "117", Text = "PEN - Peruvian Nuevo Sol - S/." },
    new SelectListItem { Value = "118", Text = "PHP - Philippine Peso - ₱" },
    new SelectListItem { Value = "119", Text = "PLN - Polish Zloty - zł" },
    new SelectListItem { Value = "120", Text = "QAR - Qatari Rial - ق.ر" },
    new SelectListItem { Value = "121", Text = "RON - Romanian Leu - lei" },
    new SelectListItem { Value = "122", Text = "RUB - Russian Ruble - ₽" },
    new SelectListItem { Value = "123", Text = "RWF - Rwandan Franc - FRw" },
    new SelectListItem { Value = "124", Text = "SVC - Salvadoran Colón - ₡" },
    new SelectListItem { Value = "125", Text = "WST - Samoan Tala - SAT" },
    new SelectListItem { Value = "126", Text = "SAR - Saudi Riyal - ﷼" },
    new SelectListItem { Value = "127", Text = "RSD - Serbian Dinar - din" },
    new SelectListItem { Value = "128", Text = "SCR - Seychellois Rupee - SRe" },
    new SelectListItem { Value = "129", Text = "SLL - Sierra Leonean Leone - Le" },
    new SelectListItem { Value = "130", Text = "SGD - Singapore Dollar - $" },
    new SelectListItem { Value = "131", Text = "SKK - Slovak Koruna - Sk" },
    new SelectListItem { Value = "132", Text = "SBD - Solomon Islands Dollar - Si$" },
    new SelectListItem { Value = "133", Text = "SOS - Somali Shilling - Sh.so." },
    new SelectListItem { Value = "134", Text = "ZAR - South African Rand - R" },
    new SelectListItem { Value = "135", Text = "KRW - South Korean Won - ₩" },
    new SelectListItem { Value = "136", Text = "XDR - Special Drawing Rights - SDR" },
    new SelectListItem { Value = "137", Text = "LKR - Sri Lankan Rupee - Rs" },
    new SelectListItem { Value = "138", Text = "SHP - St. Helena Pound - £" },
    new SelectListItem { Value = "139", Text = "SDG - Sudanese Pound - .س.ج" },
    new SelectListItem { Value = "140", Text = "SRD - Surinamese Dollar - $" },
    new SelectListItem { Value = "141", Text = "SZL - Swazi Lilangeni - E" },
    new SelectListItem { Value = "142", Text = "SEK - Swedish Krona - kr" },
    new SelectListItem { Value = "143", Text = "CHF - Swiss Franc - CHf" },
    new SelectListItem { Value = "144", Text = "SYP - Syrian Pound - LS" },
    new SelectListItem { Value = "145", Text = "STD - São Tomé and Príncipe Dobra - Db" },
    new SelectListItem { Value = "146", Text = "TJS - Tajikistani Somoni - SM" },
    new SelectListItem { Value = "147", Text = "TZS - Tanzanian Shilling - TSh" },
    new SelectListItem { Value = "148", Text = "THB - Thai Baht - ฿" },
    new SelectListItem { Value = "149", Text = "TOP - Tongan pa'anga - $" },
    new SelectListItem { Value = "150", Text = "TTD - Trinidad & Tobago Dollar - $" },
    new SelectListItem { Value = "151", Text = "TND - Tunisian Dinar - ت.د" },
    new SelectListItem { Value = "152", Text = "TRY - Turkish Lira - ₺" },
    new SelectListItem { Value = "153", Text = "TMT - Turkmenistani Manat - T" },
    new SelectListItem { Value = "154", Text = "UGX - Ugandan Shilling - USh" },
    new SelectListItem { Value = "155", Text = "UAH - Ukrainian Hryvnia - ₴" },
    new SelectListItem { Value = "156", Text = "AED - United Arab Emirates Dirham - إ.د" },
    new SelectListItem { Value = "157", Text = "UYU - Uruguayan Peso - $" },
    new SelectListItem { Value = "158", Text = "USD - US Dollar - $" },
    new SelectListItem { Value = "159", Text = "UZS - Uzbekistan Som - лв" },
    new SelectListItem { Value = "160", Text = "VUV - Vanuatu Vatu - VT" },
    new SelectListItem { Value = "161", Text = "VEF - Venezuelan Bolívar - Bs" },
    new SelectListItem { Value = "162", Text = "VND - Vietnamese Dong - ₫" },
    new SelectListItem { Value = "163", Text = "YER - Yemeni Rial - ﷼ "},
    new SelectListItem { Value = "164", Text = "ZMK - Zambian Kwacha - ZK "}
        };

        }

    }
}