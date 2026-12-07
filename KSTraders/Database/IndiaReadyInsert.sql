/*
Created On : Aug 03 2026
Created By : Pinkesh Patel
Remark     : Ready script to load India master data and full India pincode data.
*/

SET NOCOUNT ON;

/*----------------------------------------------------------------------------------
Step 1: Ensure India exists in tblCountryMaster
----------------------------------------------------------------------------------*/
IF NOT EXISTS (SELECT 1 FROM dbo.tblCountryMaster WHERE CountryName = 'India')
BEGIN
	INSERT INTO dbo.tblCountryMaster (CountryName, CountryCode, Iso2Code, Iso3Code, IsActive)
	VALUES ('India', '+91', 'IN', 'IND', 1);
END;
GO

/*----------------------------------------------------------------------------------
Step 2: Insert all India States + Union Territories (if missing)
----------------------------------------------------------------------------------*/
DECLARE @IndiaCountryId INT;
SELECT @IndiaCountryId = CountryId
FROM dbo.tblCountryMaster
WHERE CountryName = 'India';

DECLARE @IndiaStates TABLE
(
	StateName NVARCHAR(100) NOT NULL,
	StateCode NVARCHAR(10) NOT NULL
);

INSERT INTO @IndiaStates (StateName, StateCode)
VALUES
('Andhra Pradesh','AP'),
('Arunachal Pradesh','AR'),
('Assam','AS'),
('Bihar','BR'),
('Chhattisgarh','CG'),
('Goa','GA'),
('Gujarat','GJ'),
('Haryana','HR'),
('Himachal Pradesh','HP'),
('Jharkhand','JH'),
('Karnataka','KA'),
('Kerala','KL'),
('Madhya Pradesh','MP'),
('Maharashtra','MH'),
('Manipur','MN'),
('Meghalaya','ML'),
('Mizoram','MZ'),
('Nagaland','NL'),
('Odisha','OD'),
('Punjab','PB'),
('Rajasthan','RJ'),
('Sikkim','SK'),
('Tamil Nadu','TN'),
('Telangana','TS'),
('Tripura','TR'),
('Uttar Pradesh','UP'),
('Uttarakhand','UK'),
('West Bengal','WB'),
('Andaman and Nicobar Islands','AN'),
('Chandigarh','CH'),
('Dadra and Nagar Haveli and Daman and Diu','DN'),
('Delhi','DL'),
('Jammu and Kashmir','JK'),
('Ladakh','LA'),
('Lakshadweep','LD'),
('Puducherry','PY');

INSERT INTO dbo.tblStateMaster (CountryId, StateName, StateCode, IsActive)
SELECT
	@IndiaCountryId,
	S.StateName,
	S.StateCode,
	1
FROM @IndiaStates S
LEFT JOIN dbo.tblStateMaster SM
	ON SM.CountryId = @IndiaCountryId
   AND SM.StateName = S.StateName
WHERE SM.StateId IS NULL;
GO

/*----------------------------------------------------------------------------------
Step 3: Load India Post CSV (your column format) into raw import table
CSV columns:
circlename,regionname,divisionname,officename,pincode,officetype,delivery,district,statename,latitude,longitude
----------------------------------------------------------------------------------*/
IF OBJECT_ID('dbo.tblIndiaPincodeRawImport', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.tblIndiaPincodeRawImport
	(
		RawId BIGINT IDENTITY(1,1) PRIMARY KEY,
		CircleName NVARCHAR(200) NULL,
		RegionName NVARCHAR(200) NULL,
		DivisionName NVARCHAR(200) NULL,
		OfficeName NVARCHAR(200) NULL,
		Pincode NVARCHAR(10) NULL,
		OfficeType NVARCHAR(50) NULL,
		Delivery NVARCHAR(50) NULL,
		District NVARCHAR(150) NULL,
		StateName NVARCHAR(150) NULL,
		Latitude NVARCHAR(50) NULL,
		Longitude NVARCHAR(50) NULL,
		CreatedOn DATETIME NOT NULL DEFAULT GETDATE()
	);
END;
GO

-- Optional cleanup before fresh import
-- TRUNCATE TABLE dbo.tblIndiaPincodeRawImport;
-- TRUNCATE TABLE dbo.tblIndiaPincodeStaging;

-- Update file path before running
BULK INSERT dbo.tblIndiaPincodeRawImport
FROM 'C:\Data\IndiaPincodes.csv'
WITH
(
	FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	-- If your file is tab-separated, use: FIELDTERMINATOR = '0x09',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001',
	KEEPNULLS
);
GO

/*----------------------------------------------------------------------------------
Step 4: Map raw CSV data to tblIndiaPincodeStaging
City mapping used: District
----------------------------------------------------------------------------------*/
INSERT INTO dbo.tblIndiaPincodeStaging
(
	Pincode,
	StateName,
	StateCode,
	CityName,
	CountryName,
	CountryCode,
	Iso2Code,
	Iso3Code,
	IsProcessed
)
SELECT DISTINCT
	LTRIM(RTRIM(RI.Pincode)) AS Pincode,
	LTRIM(RTRIM(RI.StateName)) AS StateName,
	NULL AS StateCode,
	LTRIM(RTRIM(RI.District)) AS CityName,
	'India' AS CountryName,
	'+91' AS CountryCode,
	'IN' AS Iso2Code,
	'IND' AS Iso3Code,
	0 AS IsProcessed
FROM dbo.tblIndiaPincodeRawImport RI
WHERE NULLIF(LTRIM(RTRIM(RI.Pincode)), '') IS NOT NULL
  AND NULLIF(LTRIM(RTRIM(RI.StateName)), '') IS NOT NULL
  AND NULLIF(LTRIM(RTRIM(RI.District)), '') IS NOT NULL
  AND NOT EXISTS
	(
		SELECT 1
		FROM dbo.tblIndiaPincodeStaging IPS
		WHERE IPS.Pincode = LTRIM(RTRIM(RI.Pincode))
		  AND IPS.StateName = LTRIM(RTRIM(RI.StateName))
		  AND IPS.CityName = LTRIM(RTRIM(RI.District))
		  AND IPS.IsProcessed = 0
	);
GO

/*----------------------------------------------------------------------------------
Step 5: Normalize blank country metadata in staging
----------------------------------------------------------------------------------*/
UPDATE dbo.tblIndiaPincodeStaging
SET
	CountryName = ISNULL(NULLIF(LTRIM(RTRIM(CountryName)), ''), 'India'),
	CountryCode = ISNULL(NULLIF(LTRIM(RTRIM(CountryCode)), ''), '+91'),
	Iso2Code   = ISNULL(NULLIF(LTRIM(RTRIM(Iso2Code)), ''), 'IN'),
	Iso3Code   = ISNULL(NULLIF(LTRIM(RTRIM(Iso3Code)), ''), 'IND')
WHERE IsProcessed = 0;
GO

/*----------------------------------------------------------------------------------
Step 6: Import staging records into master tables
----------------------------------------------------------------------------------*/
EXEC dbo.USP_Location_ImportIndiaPincodeMaster;
GO

/*----------------------------------------------------------------------------------
Step 7: Validation
----------------------------------------------------------------------------------*/
SELECT COUNT(1) AS CountryCount FROM dbo.tblCountryMaster WHERE CountryName = 'India';
SELECT COUNT(1) AS StateCount FROM dbo.tblStateMaster WHERE CountryId = (SELECT TOP 1 CountryId FROM dbo.tblCountryMaster WHERE CountryName = 'India');
SELECT COUNT(1) AS CityCount FROM dbo.tblCityMaster;
SELECT COUNT(1) AS PincodeCount FROM dbo.tblPincodeMaster;
GO
