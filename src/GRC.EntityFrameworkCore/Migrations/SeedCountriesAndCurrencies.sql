-- =============================================
-- Seed Script: Countries and Currencies (COMPLETE)
-- Date: 2026-03-02
-- Description: Seeds ALL countries (195) and ALL currencies (155)
-- Safe to re-run (uses IF NOT EXISTS checks)
-- =============================================
-- IMPORTANT NOTES:
-- 1. Country.name is nvarchar(20) - some names abbreviated to fit
-- 2. Country.code is nvarchar(2) - ISO 3166-1 alpha-2
-- 3. Country.dial_code is nvarchar(5)
-- 4. Country.currency_name is nvarchar(20) - some abbreviated
-- 5. Country.currency_symbol is nvarchar(20)
-- 6. Country.currency_code is nvarchar(10) - ISO 4217
--
-- TENANT FILTER BEHAVIOR:
-- Both Country and Currency entities implement IMayHaveTenant.
-- TenantId = NULL means HOST-level data.
--
-- SalesVisitsAppService.GetAllCurrenciesForDropdown() DISABLES MayHaveTenant filter
--   -> Works correctly with TenantId = NULL
--
-- SalesAreasController._countryRepository.GetAll() does NOT disable filter
--   -> Countries with TenantId = NULL will NOT show for tenant users!
--   -> FIX: Either disable filter in controller OR use DisableFilter wrapper
--
-- This script seeds with TenantId = NULL for host-level shared data.
-- If you need tenant-specific visibility without code change,
-- run the UPDATE at the bottom with your TenantId.
-- =============================================

PRINT '=== Starting Countries and Currencies Seeding (COMPLETE) ==='

-- =============================================
-- 1. SEED COUNTRIES TABLE (195 countries)
-- =============================================
PRINT '--- Seeding Countries ---'

SET IDENTITY_INSERT dbo.Countries ON;

-- ========== MIDDLE EAST (13) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 1)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (1, NULL, 'Bahrain', 'BH', '+973', 'Bahraini Dinar', 'BD', 'BHD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 2)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (2, NULL, 'Saudi Arabia', 'SA', '+966', 'Saudi Riyal', 'SR', 'SAR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 3)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (3, NULL, 'UAE', 'AE', '+971', 'UAE Dirham', N'د.إ', 'AED');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 4)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (4, NULL, 'Kuwait', 'KW', '+965', 'Kuwaiti Dinar', 'KD', 'KWD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 5)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (5, NULL, 'Qatar', 'QA', '+974', 'Qatari Riyal', 'QR', 'QAR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 6)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (6, NULL, 'Oman', 'OM', '+968', 'Omani Rial', 'RO', 'OMR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 7)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (7, NULL, 'Iraq', 'IQ', '+964', 'Iraqi Dinar', 'ID', 'IQD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 8)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (8, NULL, 'Jordan', 'JO', '+962', 'Jordanian Dinar', 'JD', 'JOD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 9)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (9, NULL, 'Lebanon', 'LB', '+961', 'Lebanese Pound', 'LL', 'LBP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 10)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (10, NULL, 'Syria', 'SY', '+963', 'Syrian Pound', 'SP', 'SYP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 11)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (11, NULL, 'Yemen', 'YE', '+967', 'Yemeni Rial', 'YR', 'YER');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 12)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (12, NULL, 'Palestine', 'PS', '+970', 'Israeli Shekel', N'₪', 'ILS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 13)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (13, NULL, 'Iran', 'IR', '+98', 'Iranian Rial', N'﷼', 'IRR');

-- ========== NORTH AFRICA (6) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 14)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (14, NULL, 'Egypt', 'EG', '+20', 'Egyptian Pound', N'£', 'EGP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 15)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (15, NULL, 'Libya', 'LY', '+218', 'Libyan Dinar', 'LD', 'LYD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 16)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (16, NULL, 'Tunisia', 'TN', '+216', 'Tunisian Dinar', 'DT', 'TND');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 17)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (17, NULL, 'Algeria', 'DZ', '+213', 'Algerian Dinar', 'DA', 'DZD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 18)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (18, NULL, 'Morocco', 'MA', '+212', 'Moroccan Dirham', 'DH', 'MAD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 19)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (19, NULL, 'Sudan', 'SD', '+249', 'Sudanese Pound', 'SD', 'SDG');

-- ========== SUB-SAHARAN AFRICA (48) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 20)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (20, NULL, 'South Africa', 'ZA', '+27', 'South African Rand', 'R', 'ZAR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 21)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (21, NULL, 'Nigeria', 'NG', '+234', 'Nigerian Naira', N'₦', 'NGN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 22)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (22, NULL, 'Kenya', 'KE', '+254', 'Kenyan Shilling', 'KSh', 'KES');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 23)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (23, NULL, 'Ghana', 'GH', '+233', 'Ghanaian Cedi', N'₵', 'GHS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 24)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (24, NULL, 'Ethiopia', 'ET', '+251', 'Ethiopian Birr', 'Br', 'ETB');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 25)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (25, NULL, 'Tanzania', 'TZ', '+255', 'Tanzanian Shilling', 'TSh', 'TZS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 26)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (26, NULL, 'Uganda', 'UG', '+256', 'Ugandan Shilling', 'USh', 'UGX');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 27)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (27, NULL, 'Mozambique', 'MZ', '+258', 'Mozambican Metical', 'MT', 'MZN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 28)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (28, NULL, 'Madagascar', 'MG', '+261', 'Malagasy Ariary', 'Ar', 'MGA');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 29)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (29, NULL, 'Cameroon', 'CM', '+237', 'Central African CFA', 'FCFA', 'XAF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 30)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (30, NULL, 'Angola', 'AO', '+244', 'Angolan Kwanza', 'Kz', 'AOA');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 31)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (31, NULL, 'Senegal', 'SN', '+221', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 32)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (32, NULL, 'Mali', 'ML', '+223', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 33)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (33, NULL, 'Zambia', 'ZM', '+260', 'Zambian Kwacha', 'ZK', 'ZMW');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 34)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (34, NULL, 'Zimbabwe', 'ZW', '+263', 'Zimbabwean Dollar', 'Z$', 'ZWL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 35)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (35, NULL, 'Rwanda', 'RW', '+250', 'Rwandan Franc', 'RF', 'RWF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 36)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (36, NULL, 'Guinea', 'GN', '+224', 'Guinean Franc', 'FG', 'GNF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 37)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (37, NULL, 'Benin', 'BJ', '+229', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 38)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (38, NULL, 'Burundi', 'BI', '+257', 'Burundian Franc', 'FBu', 'BIF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 39)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (39, NULL, 'South Sudan', 'SS', '+211', 'South Sudanese Pound', N'£', 'SSP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 40)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (40, NULL, 'Togo', 'TG', '+228', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 41)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (41, NULL, 'Sierra Leone', 'SL', '+232', 'Sierra Leonean Leone', 'Le', 'SLE');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 42)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (42, NULL, 'Congo (DRC)', 'CD', '+243', 'Congolese Franc', 'FC', 'CDF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 43)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (43, NULL, 'Congo', 'CG', '+242', 'Central African CFA', 'FCFA', 'XAF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 44)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (44, NULL, 'Liberia', 'LR', '+231', 'Liberian Dollar', 'L$', 'LRD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 45)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (45, NULL, 'Mauritania', 'MR', '+222', 'Mauritanian Ouguiya', 'UM', 'MRU');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 46)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (46, NULL, 'Eritrea', 'ER', '+291', 'Eritrean Nakfa', 'Nfk', 'ERN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 47)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (47, NULL, 'Gambia', 'GM', '+220', 'Gambian Dalasi', 'D', 'GMD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 48)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (48, NULL, 'Botswana', 'BW', '+267', 'Botswana Pula', 'P', 'BWP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 49)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (49, NULL, 'Gabon', 'GA', '+241', 'Central African CFA', 'FCFA', 'XAF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 50)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (50, NULL, 'Lesotho', 'LS', '+266', 'Lesotho Loti', 'L', 'LSL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 51)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (51, NULL, 'Guinea-Bissau', 'GW', '+245', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 52)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (52, NULL, 'Equatorial Guinea', 'GQ', '+240', 'Central African CFA', 'FCFA', 'XAF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 53)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (53, NULL, 'Mauritius', 'MU', '+230', 'Mauritian Rupee', 'Rs', 'MUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 54)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (54, NULL, 'Eswatini', 'SZ', '+268', 'Swazi Lilangeni', 'E', 'SZL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 55)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (55, NULL, 'Djibouti', 'DJ', '+253', 'Djiboutian Franc', 'Fdj', 'DJF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 56)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (56, NULL, 'Comoros', 'KM', '+269', 'Comorian Franc', 'CF', 'KMF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 57)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (57, NULL, 'Cabo Verde', 'CV', '+238', 'Cape Verdean Escudo', '$', 'CVE');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 58)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (58, NULL, 'Sao Tome/Principe', 'ST', '+239', 'Sao Tome Dobra', 'Db', 'STN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 59)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (59, NULL, 'Seychelles', 'SC', '+248', 'Seychellois Rupee', 'Rs', 'SCR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 60)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (60, NULL, 'Burkina Faso', 'BF', '+226', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 61)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (61, NULL, 'Chad', 'TD', '+235', 'Central African CFA', 'FCFA', 'XAF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 62)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (62, NULL, 'Niger', 'NE', '+227', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 63)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (63, NULL, 'Somalia', 'SO', '+252', 'Somali Shilling', 'Sh', 'SOS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 64)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (64, NULL, 'Malawi', 'MW', '+265', 'Malawian Kwacha', 'MK', 'MWK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 65)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (65, NULL, 'Ivory Coast', 'CI', '+225', 'West African CFA', 'CFA', 'XOF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 66)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (66, NULL, 'Namibia', 'NA', '+264', 'Namibian Dollar', 'N$', 'NAD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 67)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (67, NULL, 'Central African Rep', 'CF', '+236', 'Central African CFA', 'FCFA', 'XAF');

-- ========== EUROPE (44) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 68)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (68, NULL, 'United Kingdom', 'GB', '+44', 'British Pound', N'£', 'GBP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 69)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (69, NULL, 'Germany', 'DE', '+49', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 70)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (70, NULL, 'France', 'FR', '+33', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 71)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (71, NULL, 'Italy', 'IT', '+39', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 72)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (72, NULL, 'Spain', 'ES', '+34', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 73)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (73, NULL, 'Netherlands', 'NL', '+31', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 74)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (74, NULL, 'Belgium', 'BE', '+32', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 75)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (75, NULL, 'Switzerland', 'CH', '+41', 'Swiss Franc', 'Fr', 'CHF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 76)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (76, NULL, 'Sweden', 'SE', '+46', 'Swedish Krona', 'kr', 'SEK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 77)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (77, NULL, 'Norway', 'NO', '+47', 'Norwegian Krone', 'kr', 'NOK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 78)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (78, NULL, 'Denmark', 'DK', '+45', 'Danish Krone', 'kr', 'DKK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 79)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (79, NULL, 'Finland', 'FI', '+358', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 80)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (80, NULL, 'Austria', 'AT', '+43', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 81)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (81, NULL, 'Portugal', 'PT', '+351', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 82)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (82, NULL, 'Ireland', 'IE', '+353', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 83)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (83, NULL, 'Greece', 'GR', '+30', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 84)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (84, NULL, 'Poland', 'PL', '+48', 'Polish Zloty', N'zł', 'PLN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 85)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (85, NULL, 'Czech Republic', 'CZ', '+420', 'Czech Koruna', N'Kč', 'CZK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 86)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (86, NULL, 'Romania', 'RO', '+40', 'Romanian Leu', 'lei', 'RON');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 87)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (87, NULL, 'Hungary', 'HU', '+36', 'Hungarian Forint', 'Ft', 'HUF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 88)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (88, NULL, 'Turkey', 'TR', '+90', 'Turkish Lira', N'₺', 'TRY');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 89)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (89, NULL, 'Croatia', 'HR', '+385', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 90)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (90, NULL, 'Serbia', 'RS', '+381', 'Serbian Dinar', 'din', 'RSD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 91)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (91, NULL, 'Bulgaria', 'BG', '+359', 'Bulgarian Lev', N'лв', 'BGN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 92)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (92, NULL, 'Slovakia', 'SK', '+421', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 93)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (93, NULL, 'Slovenia', 'SI', '+386', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 94)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (94, NULL, 'Lithuania', 'LT', '+370', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 95)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (95, NULL, 'Latvia', 'LV', '+371', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 96)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (96, NULL, 'Estonia', 'EE', '+372', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 97)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (97, NULL, 'Iceland', 'IS', '+354', 'Icelandic Krona', 'kr', 'ISK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 98)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (98, NULL, 'Luxembourg', 'LU', '+352', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 99)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (99, NULL, 'Malta', 'MT', '+356', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 100)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (100, NULL, 'Cyprus', 'CY', '+357', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 101)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (101, NULL, 'Albania', 'AL', '+355', 'Albanian Lek', 'L', 'ALL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 102)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (102, NULL, 'North Macedonia', 'MK', '+389', 'Macedonian Denar', 'den', 'MKD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 103)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (103, NULL, 'Montenegro', 'ME', '+382', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 104)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (104, NULL, 'Bosnia-Herzegovina', 'BA', '+387', 'Convertible Mark', 'KM', 'BAM');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 105)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (105, NULL, 'Moldova', 'MD', '+373', 'Moldovan Leu', 'L', 'MDL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 106)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (106, NULL, 'Belarus', 'BY', '+375', 'Belarusian Ruble', 'Br', 'BYN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 107)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (107, NULL, 'Ukraine', 'UA', '+380', 'Ukrainian Hryvnia', N'₴', 'UAH');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 108)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (108, NULL, 'Russia', 'RU', '+7', 'Russian Ruble', N'₽', 'RUB');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 109)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (109, NULL, 'Monaco', 'MC', '+377', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 110)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (110, NULL, 'Liechtenstein', 'LI', '+423', 'Swiss Franc', 'Fr', 'CHF');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 111)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (111, NULL, 'Andorra', 'AD', '+376', 'Euro', N'€', 'EUR');

-- ========== AMERICAS (35) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 112)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (112, NULL, 'United States', 'US', '+1', 'US Dollar', '$', 'USD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 113)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (113, NULL, 'Canada', 'CA', '+1', 'Canadian Dollar', 'C$', 'CAD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 114)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (114, NULL, 'Mexico', 'MX', '+52', 'Mexican Peso', 'MX$', 'MXN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 115)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (115, NULL, 'Brazil', 'BR', '+55', 'Brazilian Real', 'R$', 'BRL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 116)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (116, NULL, 'Argentina', 'AR', '+54', 'Argentine Peso', 'AR$', 'ARS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 117)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (117, NULL, 'Colombia', 'CO', '+57', 'Colombian Peso', 'CO$', 'COP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 118)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (118, NULL, 'Chile', 'CL', '+56', 'Chilean Peso', 'CL$', 'CLP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 119)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (119, NULL, 'Peru', 'PE', '+51', 'Peruvian Sol', 'S/', 'PEN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 120)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (120, NULL, 'Venezuela', 'VE', '+58', 'Venezuelan Bolivar', 'Bs', 'VES');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 121)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (121, NULL, 'Ecuador', 'EC', '+593', 'US Dollar', '$', 'USD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 122)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (122, NULL, 'Bolivia', 'BO', '+591', 'Bolivian Boliviano', 'Bs', 'BOB');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 123)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (123, NULL, 'Paraguay', 'PY', '+595', 'Paraguayan Guarani', N'₲', 'PYG');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 124)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (124, NULL, 'Uruguay', 'UY', '+598', 'Uruguayan Peso', '$U', 'UYU');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 125)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (125, NULL, 'Guyana', 'GY', '+592', 'Guyanese Dollar', 'G$', 'GYD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 126)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (126, NULL, 'Suriname', 'SR', '+597', 'Surinamese Dollar', 'SR$', 'SRD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 127)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (127, NULL, 'Guatemala', 'GT', '+502', 'Guatemalan Quetzal', 'Q', 'GTQ');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 128)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (128, NULL, 'Honduras', 'HN', '+504', 'Honduran Lempira', 'L', 'HNL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 129)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (129, NULL, 'El Salvador', 'SV', '+503', 'US Dollar', '$', 'USD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 130)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (130, NULL, 'Nicaragua', 'NI', '+505', 'Nicaraguan Cordoba', 'C$', 'NIO');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 131)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (131, NULL, 'Costa Rica', 'CR', '+506', 'Costa Rican Colon', N'₡', 'CRC');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 132)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (132, NULL, 'Panama', 'PA', '+507', 'Panamanian Balboa', 'B/', 'PAB');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 133)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (133, NULL, 'Cuba', 'CU', '+53', 'Cuban Peso', '$', 'CUP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 134)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (134, NULL, 'Jamaica', 'JM', '+1876', 'Jamaican Dollar', 'J$', 'JMD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 135)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (135, NULL, 'Haiti', 'HT', '+509', 'Haitian Gourde', 'G', 'HTG');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 136)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (136, NULL, 'Dominican Republic', 'DO', '+1809', 'Dominican Peso', 'RD$', 'DOP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 137)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (137, NULL, 'Trinidad & Tobago', 'TT', '+1868', 'Trinidad Dollar', 'TT$', 'TTD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 138)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (138, NULL, 'Bahamas', 'BS', '+1242', 'Bahamian Dollar', 'B$', 'BSD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 139)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (139, NULL, 'Barbados', 'BB', '+1246', 'Barbadian Dollar', 'Bds$', 'BBD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 140)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (140, NULL, 'Belize', 'BZ', '+501', 'Belize Dollar', 'BZ$', 'BZD');

-- ========== ASIA (35) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 141)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (141, NULL, 'China', 'CN', '+86', 'Chinese Yuan', N'¥', 'CNY');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 142)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (142, NULL, 'Japan', 'JP', '+81', 'Japanese Yen', N'¥', 'JPY');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 143)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (143, NULL, 'South Korea', 'KR', '+82', 'South Korean Won', N'₩', 'KRW');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 144)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (144, NULL, 'North Korea', 'KP', '+850', 'North Korean Won', N'₩', 'KPW');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 145)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (145, NULL, 'India', 'IN', '+91', 'Indian Rupee', N'₹', 'INR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 146)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (146, NULL, 'Pakistan', 'PK', '+92', 'Pakistani Rupee', 'Rs', 'PKR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 147)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (147, NULL, 'Bangladesh', 'BD', '+880', 'Bangladeshi Taka', N'৳', 'BDT');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 148)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (148, NULL, 'Indonesia', 'ID', '+62', 'Indonesian Rupiah', 'Rp', 'IDR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 149)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (149, NULL, 'Malaysia', 'MY', '+60', 'Malaysian Ringgit', 'RM', 'MYR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 150)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (150, NULL, 'Thailand', 'TH', '+66', 'Thai Baht', N'฿', 'THB');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 151)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (151, NULL, 'Philippines', 'PH', '+63', 'Philippine Peso', N'₱', 'PHP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 152)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (152, NULL, 'Vietnam', 'VN', '+84', 'Vietnamese Dong', N'₫', 'VND');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 153)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (153, NULL, 'Singapore', 'SG', '+65', 'Singapore Dollar', 'S$', 'SGD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 154)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (154, NULL, 'Hong Kong', 'HK', '+852', 'Hong Kong Dollar', 'HK$', 'HKD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 155)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (155, NULL, 'Taiwan', 'TW', '+886', 'Taiwan Dollar', 'NT$', 'TWD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 156)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (156, NULL, 'Sri Lanka', 'LK', '+94', 'Sri Lankan Rupee', 'Rs', 'LKR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 157)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (157, NULL, 'Nepal', 'NP', '+977', 'Nepalese Rupee', 'Rs', 'NPR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 158)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (158, NULL, 'Myanmar', 'MM', '+95', 'Myanmar Kyat', 'K', 'MMK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 159)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (159, NULL, 'Cambodia', 'KH', '+855', 'Cambodian Riel', N'៛', 'KHR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 160)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (160, NULL, 'Laos', 'LA', '+856', 'Lao Kip', N'₭', 'LAK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 161)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (161, NULL, 'Mongolia', 'MN', '+976', 'Mongolian Tugrik', N'₮', 'MNT');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 162)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (162, NULL, 'Brunei', 'BN', '+673', 'Brunei Dollar', 'B$', 'BND');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 163)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (163, NULL, 'Maldives', 'MV', '+960', 'Maldivian Rufiyaa', 'Rf', 'MVR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 164)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (164, NULL, 'Bhutan', 'BT', '+975', 'Bhutanese Ngultrum', 'Nu', 'BTN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 165)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (165, NULL, 'Timor-Leste', 'TL', '+670', 'US Dollar', '$', 'USD');

-- ========== CENTRAL ASIA & CAUCASUS (13) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 166)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (166, NULL, 'Afghanistan', 'AF', '+93', 'Afghan Afghani', N'؋', 'AFN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 167)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (167, NULL, 'Kazakhstan', 'KZ', '+7', 'Kazakhstani Tenge', N'₸', 'KZT');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 168)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (168, NULL, 'Uzbekistan', 'UZ', '+998', 'Uzbekistani Som', 'som', 'UZS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 169)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (169, NULL, 'Turkmenistan', 'TM', '+993', 'Turkmen Manat', 'T', 'TMT');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 170)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (170, NULL, 'Tajikistan', 'TJ', '+992', 'Tajikistani Somoni', 'SM', 'TJS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 171)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (171, NULL, 'Kyrgyzstan', 'KG', '+996', 'Kyrgystani Som', 'som', 'KGS');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 172)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (172, NULL, 'Azerbaijan', 'AZ', '+994', 'Azerbaijani Manat', N'₼', 'AZN');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 173)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (173, NULL, 'Georgia', 'GE', '+995', 'Georgian Lari', N'₾', 'GEL');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 174)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (174, NULL, 'Armenia', 'AM', '+374', 'Armenian Dram', N'֏', 'AMD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 175)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (175, NULL, 'Israel', 'IL', '+972', 'Israeli Shekel', N'₪', 'ILS');

-- ========== OCEANIA (14) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 176)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (176, NULL, 'Australia', 'AU', '+61', 'Australian Dollar', 'A$', 'AUD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 177)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (177, NULL, 'New Zealand', 'NZ', '+64', 'New Zealand Dollar', 'NZ$', 'NZD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 178)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (178, NULL, 'Papua New Guinea', 'PG', '+675', 'Papua New Guinea Kina', 'K', 'PGK');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 179)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (179, NULL, 'Fiji', 'FJ', '+679', 'Fijian Dollar', 'FJ$', 'FJD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 180)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (180, NULL, 'Solomon Islands', 'SB', '+677', 'Solomon Islands Dlr', 'SI$', 'SBD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 181)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (181, NULL, 'Vanuatu', 'VU', '+678', 'Vanuatu Vatu', 'VT', 'VUV');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 182)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (182, NULL, 'Samoa', 'WS', '+685', 'Samoan Tala', 'WS$', 'WST');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 183)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (183, NULL, 'Kiribati', 'KI', '+686', 'Australian Dollar', 'A$', 'AUD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 184)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (184, NULL, 'Tonga', 'TO', '+676', 'Tongan Paanga', 'T$', 'TOP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 185)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (185, NULL, 'Micronesia', 'FM', '+691', 'US Dollar', '$', 'USD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 186)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (186, NULL, 'Palau', 'PW', '+680', 'US Dollar', '$', 'USD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 187)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (187, NULL, 'Marshall Islands', 'MH', '+692', 'US Dollar', '$', 'USD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 188)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (188, NULL, 'Tuvalu', 'TV', '+688', 'Australian Dollar', 'A$', 'AUD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 189)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (189, NULL, 'Nauru', 'NR', '+674', 'Australian Dollar', 'A$', 'AUD');

-- ========== REMAINING (6) ==========
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 190)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (190, NULL, 'Macao', 'MO', '+853', 'Macanese Pataca', 'MOP$', 'MOP');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 191)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (191, NULL, 'Kosovo', 'XK', '+383', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 192)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (192, NULL, 'Vatican City', 'VA', '+379', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 193)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (193, NULL, 'San Marino', 'SM', '+378', 'Euro', N'€', 'EUR');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 194)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (194, NULL, 'Bermuda', 'BM', '+1441', 'Bermudian Dollar', 'BD$', 'BMD');
IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE Id = 195)
INSERT INTO dbo.Countries (Id, TenantId, name, code, dial_code, currency_name, currency_symbol, currency_code) VALUES (195, NULL, 'Cayman Islands', 'KY', '+1345', 'Cayman Islands Dlr', 'CI$', 'KYD');

SET IDENTITY_INSERT dbo.Countries OFF;

PRINT '--- Countries seeded: 195 records ---'


-- =============================================
-- 2. SEED CURRENCIES TABLE (155 unique currencies)
-- =============================================
PRINT '--- Seeding Currencies ---'

SET IDENTITY_INSERT dbo.Currencies ON;

-- GCC & Middle East
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 1)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (1, NULL, 'Bahrain', 'Bahraini Dinar', 'BHD', 'BD');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 2)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (2, NULL, 'Saudi Arabia', 'Saudi Riyal', 'SAR', 'SR');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 3)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (3, NULL, 'United Arab Emirates', 'UAE Dirham', 'AED', N'د.إ');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 4)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (4, NULL, 'Kuwait', 'Kuwaiti Dinar', 'KWD', 'KD');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 5)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (5, NULL, 'Qatar', 'Qatari Riyal', 'QAR', 'QR');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 6)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (6, NULL, 'Oman', 'Omani Rial', 'OMR', 'RO');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 7)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (7, NULL, 'Iraq', 'Iraqi Dinar', 'IQD', 'ID');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 8)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (8, NULL, 'Jordan', 'Jordanian Dinar', 'JOD', 'JD');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 9)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (9, NULL, 'Lebanon', 'Lebanese Pound', 'LBP', 'LL');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 10)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (10, NULL, 'Syria', 'Syrian Pound', 'SYP', 'SP');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 11)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (11, NULL, 'Yemen', 'Yemeni Rial', 'YER', 'YR');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 12)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (12, NULL, 'Iran', 'Iranian Rial', 'IRR', N'﷼');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 13)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (13, NULL, 'Israel', 'Israeli Shekel', 'ILS', N'₪');

-- North Africa
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 14)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (14, NULL, 'Egypt', 'Egyptian Pound', 'EGP', N'£');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 15)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (15, NULL, 'Libya', 'Libyan Dinar', 'LYD', 'LD');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 16)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (16, NULL, 'Tunisia', 'Tunisian Dinar', 'TND', 'DT');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 17)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (17, NULL, 'Algeria', 'Algerian Dinar', 'DZD', 'DA');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 18)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (18, NULL, 'Morocco', 'Moroccan Dirham', 'MAD', 'DH');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 19)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (19, NULL, 'Sudan', 'Sudanese Pound', 'SDG', 'SD');

-- Major World Currencies
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 20)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (20, NULL, 'United States', 'US Dollar', 'USD', '$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 21)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (21, NULL, 'United Kingdom', 'British Pound', 'GBP', N'£');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 22)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (22, NULL, 'Eurozone', 'Euro', 'EUR', N'€');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 23)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (23, NULL, 'Japan', 'Japanese Yen', 'JPY', N'¥');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 24)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (24, NULL, 'China', 'Chinese Yuan', 'CNY', N'¥');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 25)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (25, NULL, 'Switzerland', 'Swiss Franc', 'CHF', 'Fr');

-- Asia
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 26)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (26, NULL, 'India', 'Indian Rupee', 'INR', N'₹');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 27)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (27, NULL, 'Pakistan', 'Pakistani Rupee', 'PKR', 'Rs');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 28)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (28, NULL, 'Bangladesh', 'Bangladeshi Taka', 'BDT', N'৳');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 29)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (29, NULL, 'South Korea', 'South Korean Won', 'KRW', N'₩');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 30)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (30, NULL, 'Indonesia', 'Indonesian Rupiah', 'IDR', 'Rp');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 31)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (31, NULL, 'Malaysia', 'Malaysian Ringgit', 'MYR', 'RM');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 32)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (32, NULL, 'Thailand', 'Thai Baht', 'THB', N'฿');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 33)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (33, NULL, 'Philippines', 'Philippine Peso', 'PHP', N'₱');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 34)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (34, NULL, 'Vietnam', 'Vietnamese Dong', 'VND', N'₫');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 35)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (35, NULL, 'Singapore', 'Singapore Dollar', 'SGD', 'S$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 36)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (36, NULL, 'Hong Kong', 'Hong Kong Dollar', 'HKD', 'HK$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 37)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (37, NULL, 'Taiwan', 'Taiwan Dollar', 'TWD', 'NT$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 38)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (38, NULL, 'Sri Lanka', 'Sri Lankan Rupee', 'LKR', 'Rs');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 39)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (39, NULL, 'Nepal', 'Nepalese Rupee', 'NPR', 'Rs');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 40)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (40, NULL, 'Myanmar', 'Myanmar Kyat', 'MMK', 'K');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 41)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (41, NULL, 'Cambodia', 'Cambodian Riel', 'KHR', N'៛');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 42)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (42, NULL, 'Laos', 'Lao Kip', 'LAK', N'₭');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 43)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (43, NULL, 'Mongolia', 'Mongolian Tugrik', 'MNT', N'₮');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 44)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (44, NULL, 'Brunei', 'Brunei Dollar', 'BND', 'B$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 45)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (45, NULL, 'Maldives', 'Maldivian Rufiyaa', 'MVR', 'Rf');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 46)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (46, NULL, 'Bhutan', 'Bhutanese Ngultrum', 'BTN', 'Nu');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 47)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (47, NULL, 'North Korea', 'North Korean Won', 'KPW', N'₩');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 48)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (48, NULL, 'Macao', 'Macanese Pataca', 'MOP', 'MOP$');

-- Oceania
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 49)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (49, NULL, 'Australia', 'Australian Dollar', 'AUD', 'A$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 50)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (50, NULL, 'New Zealand', 'New Zealand Dollar', 'NZD', 'NZ$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 51)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (51, NULL, 'Papua New Guinea', 'Papua New Guinea Kina', 'PGK', 'K');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 52)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (52, NULL, 'Fiji', 'Fijian Dollar', 'FJD', 'FJ$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 53)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (53, NULL, 'Solomon Islands', 'Solomon Islands Dollar', 'SBD', 'SI$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 54)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (54, NULL, 'Vanuatu', 'Vanuatu Vatu', 'VUV', 'VT');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 55)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (55, NULL, 'Samoa', 'Samoan Tala', 'WST', 'WS$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 56)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (56, NULL, 'Tonga', 'Tongan Paanga', 'TOP', 'T$');

-- Americas
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 57)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (57, NULL, 'Canada', 'Canadian Dollar', 'CAD', 'C$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 58)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (58, NULL, 'Mexico', 'Mexican Peso', 'MXN', 'MX$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 59)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (59, NULL, 'Brazil', 'Brazilian Real', 'BRL', 'R$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 60)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (60, NULL, 'Argentina', 'Argentine Peso', 'ARS', 'AR$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 61)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (61, NULL, 'Colombia', 'Colombian Peso', 'COP', 'CO$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 62)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (62, NULL, 'Chile', 'Chilean Peso', 'CLP', 'CL$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 63)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (63, NULL, 'Peru', 'Peruvian Sol', 'PEN', 'S/');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 64)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (64, NULL, 'Venezuela', 'Venezuelan Bolivar', 'VES', 'Bs');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 65)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (65, NULL, 'Bolivia', 'Bolivian Boliviano', 'BOB', 'Bs');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 66)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (66, NULL, 'Paraguay', 'Paraguayan Guarani', 'PYG', N'₲');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 67)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (67, NULL, 'Uruguay', 'Uruguayan Peso', 'UYU', '$U');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 68)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (68, NULL, 'Guyana', 'Guyanese Dollar', 'GYD', 'G$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 69)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (69, NULL, 'Suriname', 'Surinamese Dollar', 'SRD', 'SR$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 70)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (70, NULL, 'Guatemala', 'Guatemalan Quetzal', 'GTQ', 'Q');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 71)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (71, NULL, 'Honduras', 'Honduran Lempira', 'HNL', 'L');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 72)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (72, NULL, 'Nicaragua', 'Nicaraguan Cordoba', 'NIO', 'C$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 73)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (73, NULL, 'Costa Rica', 'Costa Rican Colon', 'CRC', N'₡');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 74)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (74, NULL, 'Panama', 'Panamanian Balboa', 'PAB', 'B/');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 75)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (75, NULL, 'Cuba', 'Cuban Peso', 'CUP', '$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 76)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (76, NULL, 'Jamaica', 'Jamaican Dollar', 'JMD', 'J$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 77)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (77, NULL, 'Haiti', 'Haitian Gourde', 'HTG', 'G');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 78)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (78, NULL, 'Dominican Republic', 'Dominican Peso', 'DOP', 'RD$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 79)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (79, NULL, 'Trinidad & Tobago', 'Trinidad Dollar', 'TTD', 'TT$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 80)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (80, NULL, 'Bahamas', 'Bahamian Dollar', 'BSD', 'B$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 81)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (81, NULL, 'Barbados', 'Barbadian Dollar', 'BBD', 'Bds$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 82)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (82, NULL, 'Belize', 'Belize Dollar', 'BZD', 'BZ$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 83)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (83, NULL, 'Bermuda', 'Bermudian Dollar', 'BMD', 'BD$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 84)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (84, NULL, 'Cayman Islands', 'Cayman Islands Dollar', 'KYD', 'CI$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 85)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (85, NULL, 'East Caribbean', 'East Caribbean Dollar', 'XCD', 'EC$');

-- Europe (non-Euro)
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 86)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (86, NULL, 'Sweden', 'Swedish Krona', 'SEK', 'kr');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 87)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (87, NULL, 'Norway', 'Norwegian Krone', 'NOK', 'kr');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 88)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (88, NULL, 'Denmark', 'Danish Krone', 'DKK', 'kr');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 89)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (89, NULL, 'Iceland', 'Icelandic Krona', 'ISK', 'kr');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 90)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (90, NULL, 'Poland', 'Polish Zloty', 'PLN', N'zł');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 91)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (91, NULL, 'Czech Republic', 'Czech Koruna', 'CZK', N'Kč');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 92)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (92, NULL, 'Hungary', 'Hungarian Forint', 'HUF', 'Ft');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 93)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (93, NULL, 'Romania', 'Romanian Leu', 'RON', 'lei');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 94)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (94, NULL, 'Bulgaria', 'Bulgarian Lev', 'BGN', N'лв');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 95)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (95, NULL, 'Serbia', 'Serbian Dinar', 'RSD', 'din');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 96)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (96, NULL, 'Turkey', 'Turkish Lira', 'TRY', N'₺');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 97)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (97, NULL, 'Russia', 'Russian Ruble', 'RUB', N'₽');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 98)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (98, NULL, 'Ukraine', 'Ukrainian Hryvnia', 'UAH', N'₴');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 99)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (99, NULL, 'Albania', 'Albanian Lek', 'ALL', 'L');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 100)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (100, NULL, 'North Macedonia', 'Macedonian Denar', 'MKD', 'den');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 101)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (101, NULL, 'Bosnia-Herzegovina', 'Convertible Mark', 'BAM', 'KM');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 102)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (102, NULL, 'Moldova', 'Moldovan Leu', 'MDL', 'L');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 103)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (103, NULL, 'Belarus', 'Belarusian Ruble', 'BYN', 'Br');

-- Central Asia & Caucasus
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 104)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (104, NULL, 'Afghanistan', 'Afghan Afghani', 'AFN', N'؋');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 105)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (105, NULL, 'Kazakhstan', 'Kazakhstani Tenge', 'KZT', N'₸');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 106)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (106, NULL, 'Uzbekistan', 'Uzbekistani Som', 'UZS', 'som');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 107)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (107, NULL, 'Turkmenistan', 'Turkmen Manat', 'TMT', 'T');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 108)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (108, NULL, 'Tajikistan', 'Tajikistani Somoni', 'TJS', 'SM');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 109)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (109, NULL, 'Kyrgyzstan', 'Kyrgystani Som', 'KGS', 'som');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 110)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (110, NULL, 'Azerbaijan', 'Azerbaijani Manat', 'AZN', N'₼');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 111)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (111, NULL, 'Georgia', 'Georgian Lari', 'GEL', N'₾');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 112)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (112, NULL, 'Armenia', 'Armenian Dram', 'AMD', N'֏');

-- Sub-Saharan Africa
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 113)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (113, NULL, 'South Africa', 'South African Rand', 'ZAR', 'R');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 114)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (114, NULL, 'Nigeria', 'Nigerian Naira', 'NGN', N'₦');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 115)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (115, NULL, 'Kenya', 'Kenyan Shilling', 'KES', 'KSh');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 116)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (116, NULL, 'Ghana', 'Ghanaian Cedi', 'GHS', N'₵');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 117)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (117, NULL, 'Ethiopia', 'Ethiopian Birr', 'ETB', 'Br');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 118)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (118, NULL, 'Tanzania', 'Tanzanian Shilling', 'TZS', 'TSh');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 119)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (119, NULL, 'Uganda', 'Ugandan Shilling', 'UGX', 'USh');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 120)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (120, NULL, 'Mozambique', 'Mozambican Metical', 'MZN', 'MT');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 121)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (121, NULL, 'Madagascar', 'Malagasy Ariary', 'MGA', 'Ar');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 122)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (122, NULL, 'Angola', 'Angolan Kwanza', 'AOA', 'Kz');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 123)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (123, NULL, 'West Africa', 'West African CFA Franc', 'XOF', 'CFA');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 124)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (124, NULL, 'Central Africa', 'Central African CFA', 'XAF', 'FCFA');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 125)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (125, NULL, 'Zambia', 'Zambian Kwacha', 'ZMW', 'ZK');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 126)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (126, NULL, 'Zimbabwe', 'Zimbabwean Dollar', 'ZWL', 'Z$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 127)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (127, NULL, 'Rwanda', 'Rwandan Franc', 'RWF', 'RF');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 128)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (128, NULL, 'Guinea', 'Guinean Franc', 'GNF', 'FG');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 129)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (129, NULL, 'Burundi', 'Burundian Franc', 'BIF', 'FBu');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 130)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (130, NULL, 'South Sudan', 'South Sudanese Pound', 'SSP', N'£');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 131)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (131, NULL, 'Sierra Leone', 'Sierra Leonean Leone', 'SLE', 'Le');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 132)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (132, NULL, 'Congo (DRC)', 'Congolese Franc', 'CDF', 'FC');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 133)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (133, NULL, 'Liberia', 'Liberian Dollar', 'LRD', 'L$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 134)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (134, NULL, 'Mauritania', 'Mauritanian Ouguiya', 'MRU', 'UM');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 135)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (135, NULL, 'Eritrea', 'Eritrean Nakfa', 'ERN', 'Nfk');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 136)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (136, NULL, 'Gambia', 'Gambian Dalasi', 'GMD', 'D');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 137)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (137, NULL, 'Botswana', 'Botswana Pula', 'BWP', 'P');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 138)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (138, NULL, 'Lesotho', 'Lesotho Loti', 'LSL', 'L');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 139)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (139, NULL, 'Mauritius', 'Mauritian Rupee', 'MUR', 'Rs');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 140)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (140, NULL, 'Eswatini', 'Swazi Lilangeni', 'SZL', 'E');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 141)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (141, NULL, 'Djibouti', 'Djiboutian Franc', 'DJF', 'Fdj');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 142)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (142, NULL, 'Comoros', 'Comorian Franc', 'KMF', 'CF');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 143)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (143, NULL, 'Cabo Verde', 'Cape Verdean Escudo', 'CVE', '$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 144)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (144, NULL, 'Sao Tome & Principe', 'Sao Tome Dobra', 'STN', 'Db');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 145)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (145, NULL, 'Seychelles', 'Seychellois Rupee', 'SCR', 'Rs');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 146)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (146, NULL, 'Somalia', 'Somali Shilling', 'SOS', 'Sh');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 147)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (147, NULL, 'Malawi', 'Malawian Kwacha', 'MWK', 'MK');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 148)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (148, NULL, 'Namibia', 'Namibian Dollar', 'NAD', 'N$');

-- Special / Precious Metals / International
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 149)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (149, NULL, 'International', 'SDR (IMF)', 'XDR', 'SDR');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 150)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (150, NULL, 'Precious Metal', 'Gold (Troy Ounce)', 'XAU', 'Au');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 151)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (151, NULL, 'Precious Metal', 'Silver (Troy Ounce)', 'XAG', 'Ag');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 152)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (152, NULL, 'CFP Region', 'CFP Franc', 'XPF', 'F');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 153)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (153, NULL, 'Cuba', 'Cuban Conv. Peso', 'CUC', '$');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 154)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (154, NULL, 'Mauritania (old)', 'Ouguiya (old)', 'MRO', 'UM');
IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE Id = 155)
INSERT INTO dbo.Currencies (Id, TenantId, Country, CurrencyName, Code, Symbol) VALUES (155, NULL, 'Crypto', 'Bitcoin', 'BTC', N'₿');

SET IDENTITY_INSERT dbo.Currencies OFF;

PRINT '--- Currencies seeded: 155 records ---'


-- =============================================
-- VERIFICATION
-- =============================================
PRINT ''
PRINT '=== Verification ==='

SELECT 'Countries' AS TableName, COUNT(*) AS TotalRecords FROM dbo.Countries;
SELECT 'Currencies' AS TableName, COUNT(*) AS TotalRecords FROM dbo.Currencies;

-- Show region breakdown
SELECT 'Countries by Region' AS Info;
SELECT
    CASE
        WHEN Id BETWEEN 1 AND 13 THEN 'Middle East'
        WHEN Id BETWEEN 14 AND 19 THEN 'North Africa'
        WHEN Id BETWEEN 20 AND 67 THEN 'Sub-Saharan Africa'
        WHEN Id BETWEEN 68 AND 111 THEN 'Europe'
        WHEN Id BETWEEN 112 AND 140 THEN 'Americas'
        WHEN Id BETWEEN 141 AND 165 THEN 'Asia'
        WHEN Id BETWEEN 166 AND 175 THEN 'Central Asia/Caucasus'
        WHEN Id BETWEEN 176 AND 189 THEN 'Oceania'
        ELSE 'Other'
    END AS Region,
    COUNT(*) AS CountryCount
FROM dbo.Countries
GROUP BY CASE
        WHEN Id BETWEEN 1 AND 13 THEN 'Middle East'
        WHEN Id BETWEEN 14 AND 19 THEN 'North Africa'
        WHEN Id BETWEEN 20 AND 67 THEN 'Sub-Saharan Africa'
        WHEN Id BETWEEN 68 AND 111 THEN 'Europe'
        WHEN Id BETWEEN 112 AND 140 THEN 'Americas'
        WHEN Id BETWEEN 141 AND 165 THEN 'Asia'
        WHEN Id BETWEEN 166 AND 175 THEN 'Central Asia/Caucasus'
        WHEN Id BETWEEN 176 AND 189 THEN 'Oceania'
        ELSE 'Other'
    END
ORDER BY Region;

PRINT '=== Seeding Complete ==='


-- =============================================
-- OPTIONAL: Fix tenant visibility for SalesAreas
-- =============================================
-- IMPORTANT: The SalesAreasController does NOT disable MayHaveTenant filter
-- when loading countries. This means countries with TenantId = NULL
-- won't show in the dropdown for tenant users.
--
-- Option A: Run this UPDATE with your TenantId to make data visible:
-- UPDATE dbo.Countries SET TenantId = @YourTenantId WHERE TenantId IS NULL;
-- UPDATE dbo.Currencies SET TenantId = @YourTenantId WHERE TenantId IS NULL;
--
-- Option B (Recommended): Fix the SalesAreasController to disable the filter:
-- In SalesAreasController.cs, wrap the country query:
--   using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
--   {
--       var countries = await _countryRepository.GetAll()...
--   }
-- =============================================
