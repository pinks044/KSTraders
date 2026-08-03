/*
Created On : Aug 03 2026
Created By : Pinkesh Patel
Remark     : Location master tables and procedures for Country, State, City, and India Pincode.
*/

IF OBJECT_ID('dbo.tblPincodeMaster', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.tblPincodeMaster
	(
		PincodeId INT IDENTITY(1,1) PRIMARY KEY,
		CityId INT NOT NULL,
		Pincode NVARCHAR(10) NOT NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_PincodeMaster_IsActive DEFAULT (1),
		CONSTRAINT UQ_PincodeMaster_Pincode_City UNIQUE (Pincode, CityId)
	);
END;
GO

IF OBJECT_ID('dbo.tblCityMaster', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.tblCityMaster
	(
		CityId INT IDENTITY(1,1) PRIMARY KEY,
		StateId INT NOT NULL,
		CityName NVARCHAR(100) NOT NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_CityMaster_IsActive DEFAULT (1),
		CONSTRAINT UQ_CityMaster_State_City UNIQUE (StateId, CityName)
	);
END;
GO

IF OBJECT_ID('dbo.tblStateMaster', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.tblStateMaster
	(
		StateId INT IDENTITY(1,1) PRIMARY KEY,
		CountryId INT NOT NULL,
		StateName NVARCHAR(100) NOT NULL,
		StateCode NVARCHAR(10) NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_StateMaster_IsActive DEFAULT (1),
		CONSTRAINT UQ_StateMaster_Country_State UNIQUE (CountryId, StateName)
	);
END;
GO

IF OBJECT_ID('dbo.tblCountryMaster', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.tblCountryMaster
	(
		CountryId INT IDENTITY(1,1) PRIMARY KEY,
		CountryName NVARCHAR(100) NOT NULL,
		CountryCode NVARCHAR(10) NULL,
		Iso2Code NVARCHAR(2) NULL,
		Iso3Code NVARCHAR(3) NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_CountryMaster_IsActive DEFAULT (1),
		CONSTRAINT UQ_CountryMaster_CountryName UNIQUE (CountryName)
	);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_StateMaster_CountryMaster')
BEGIN
	ALTER TABLE dbo.tblStateMaster
	ADD CONSTRAINT FK_StateMaster_CountryMaster
	FOREIGN KEY (CountryId) REFERENCES dbo.tblCountryMaster(CountryId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_CityMaster_StateMaster')
BEGIN
	ALTER TABLE dbo.tblCityMaster
	ADD CONSTRAINT FK_CityMaster_StateMaster
	FOREIGN KEY (StateId) REFERENCES dbo.tblStateMaster(StateId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PincodeMaster_CityMaster')
BEGIN
	ALTER TABLE dbo.tblPincodeMaster
	ADD CONSTRAINT FK_PincodeMaster_CityMaster
	FOREIGN KEY (CityId) REFERENCES dbo.tblCityMaster(CityId);
END;
GO

-- Indexes
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CountryMaster_IsActive' AND object_id = OBJECT_ID('dbo.tblCountryMaster'))
	CREATE NONCLUSTERED INDEX IX_CountryMaster_IsActive ON dbo.tblCountryMaster(IsActive);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StateMaster_CountryId_IsActive' AND object_id = OBJECT_ID('dbo.tblStateMaster'))
	CREATE NONCLUSTERED INDEX IX_StateMaster_CountryId_IsActive ON dbo.tblStateMaster(CountryId, IsActive);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CityMaster_StateId_IsActive' AND object_id = OBJECT_ID('dbo.tblCityMaster'))
	CREATE NONCLUSTERED INDEX IX_CityMaster_StateId_IsActive ON dbo.tblCityMaster(StateId, IsActive);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PincodeMaster_Pincode_IsActive' AND object_id = OBJECT_ID('dbo.tblPincodeMaster'))
	CREATE NONCLUSTERED INDEX IX_PincodeMaster_Pincode_IsActive ON dbo.tblPincodeMaster(Pincode, IsActive);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tblCountryMaster WHERE CountryName = 'India')
BEGIN
	INSERT INTO dbo.tblCountryMaster (CountryName, CountryCode, Iso2Code, Iso3Code)
	VALUES ('India', '+91', 'IN', 'IND');
END;
GO

IF OBJECT_ID('dbo.tblIndiaPincodeStaging', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.tblIndiaPincodeStaging
	(
		StagingId BIGINT IDENTITY(1,1) PRIMARY KEY,
		Pincode NVARCHAR(10) NOT NULL,
		StateName NVARCHAR(100) NOT NULL,
		StateCode NVARCHAR(10) NULL,
		CityName NVARCHAR(100) NOT NULL,
		CountryName NVARCHAR(100) NOT NULL DEFAULT ('India'),
		CountryCode NVARCHAR(10) NULL,
		Iso2Code NVARCHAR(2) NULL,
		Iso3Code NVARCHAR(3) NULL,
		IsProcessed BIT NOT NULL DEFAULT (0),
		CreatedOn DATETIME NOT NULL DEFAULT GETDATE()
	);
END;
GO

/*
To load whole India zipcode:
1) Bulk import all India pincode CSV into dbo.tblIndiaPincodeStaging.
2) Execute USP_Location_ImportIndiaPincodeMaster.
*/

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Location_ImportIndiaPincodeMaster')
	DROP PROCEDURE dbo.USP_Location_ImportIndiaPincodeMaster;
GO

/*-----------------------------------------------------------------------------------------------------
	NAME            : USP_Location_ImportIndiaPincodeMaster
	DESCRIPTION     : Imports complete India pincode data from staging into tblCountryMaster/tblStateMaster/tblCityMaster/tblPincodeMaster.
	REMARKS         : Load dbo.tblIndiaPincodeStaging first, then run this procedure.

	HISTORY
	Created By      : Pinkesh Patel
	Created On      : 03-Aug-2026
------------------------------------------------------------------------------------------------------*/
CREATE PROCEDURE dbo.USP_Location_ImportIndiaPincodeMaster
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		INSERT INTO dbo.tblCountryMaster (CountryName, CountryCode, Iso2Code, Iso3Code)
		SELECT DISTINCT
			IPS.CountryName,
			IPS.CountryCode,
			IPS.Iso2Code,
			IPS.Iso3Code
		FROM dbo.tblIndiaPincodeStaging IPS
		LEFT JOIN dbo.tblCountryMaster CM ON CM.CountryName = IPS.CountryName
		WHERE IPS.IsProcessed = 0
		  AND CM.CountryId IS NULL;

		INSERT INTO dbo.tblStateMaster (CountryId, StateName, StateCode)
		SELECT DISTINCT
			CM.CountryId,
			IPS.StateName,
			IPS.StateCode
		FROM dbo.tblIndiaPincodeStaging IPS
		INNER JOIN dbo.tblCountryMaster CM ON CM.CountryName = IPS.CountryName
		LEFT JOIN dbo.tblStateMaster SM ON SM.CountryId = CM.CountryId AND SM.StateName = IPS.StateName
		WHERE IPS.IsProcessed = 0
		  AND SM.StateId IS NULL;

		INSERT INTO dbo.tblCityMaster (StateId, CityName)
		SELECT DISTINCT
			SM.StateId,
			IPS.CityName
		FROM dbo.tblIndiaPincodeStaging IPS
		INNER JOIN dbo.tblCountryMaster CM ON CM.CountryName = IPS.CountryName
		INNER JOIN dbo.tblStateMaster SM ON SM.CountryId = CM.CountryId AND SM.StateName = IPS.StateName
		LEFT JOIN dbo.tblCityMaster CYM ON CYM.StateId = SM.StateId AND CYM.CityName = IPS.CityName
		WHERE IPS.IsProcessed = 0
		  AND CYM.CityId IS NULL;

		INSERT INTO dbo.tblPincodeMaster (CityId, Pincode)
		SELECT DISTINCT
			CYM.CityId,
			IPS.Pincode
		FROM dbo.tblIndiaPincodeStaging IPS
		INNER JOIN dbo.tblCountryMaster CM ON CM.CountryName = IPS.CountryName
		INNER JOIN dbo.tblStateMaster SM ON SM.CountryId = CM.CountryId AND SM.StateName = IPS.StateName
		INNER JOIN dbo.tblCityMaster CYM ON CYM.StateId = SM.StateId AND CYM.CityName = IPS.CityName
		LEFT JOIN dbo.tblPincodeMaster PM ON PM.CityId = CYM.CityId AND PM.Pincode = IPS.Pincode
		WHERE IPS.IsProcessed = 0
		  AND PM.PincodeId IS NULL;

		UPDATE dbo.tblIndiaPincodeStaging
		SET IsProcessed = 1
		WHERE IsProcessed = 0;

		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;

		THROW;
	END CATCH
END;
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Location_GetCountries')
	DROP PROCEDURE dbo.USP_Location_GetCountries;
GO

/*-----------------------------------------------------------------------------------------------------
	NAME            : USP_Location_GetCountries
	DESCRIPTION     : Returns active countries for location dropdown.
	REMARKS         : Used by UI for Country list.

	HISTORY
	Created By      : Pinkesh Patel
	Created On      : 03-Aug-2026
------------------------------------------------------------------------------------------------------*/
CREATE PROCEDURE dbo.USP_Location_GetCountries
AS
BEGIN
	SET NOCOUNT ON;
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

	SELECT
		CM.CountryId,
		CM.CountryName
	FROM dbo.tblCountryMaster CM
	WHERE CM.IsActive = 1
	ORDER BY CM.CountryName;
END;
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Location_GetStatesByCountry')
	DROP PROCEDURE dbo.USP_Location_GetStatesByCountry;
GO

/*-----------------------------------------------------------------------------------------------------
	NAME            : USP_Location_GetStatesByCountry
	DESCRIPTION     : Returns active states by country.
	REMARKS         : Used by cascading State dropdown.

	HISTORY
	Created By      : Pinkesh Patel
	Created On      : 03-Aug-2026
------------------------------------------------------------------------------------------------------*/
CREATE PROCEDURE dbo.USP_Location_GetStatesByCountry
	@CountryId INT
AS
BEGIN
	SET NOCOUNT ON;
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

	SELECT
		SM.StateId,
		SM.CountryId,
		SM.StateName
	FROM dbo.tblStateMaster SM
	WHERE SM.CountryId = @CountryId
	  AND SM.IsActive = 1
	ORDER BY SM.StateName;
END;
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Location_GetCitiesByState')
	DROP PROCEDURE dbo.USP_Location_GetCitiesByState;
GO

/*-----------------------------------------------------------------------------------------------------
	NAME            : USP_Location_GetCitiesByState
	DESCRIPTION     : Returns active cities by state.
	REMARKS         : Used by cascading City dropdown.

	HISTORY
	Created By      : Pinkesh Patel
	Created On      : 03-Aug-2026
------------------------------------------------------------------------------------------------------*/
CREATE PROCEDURE dbo.USP_Location_GetCitiesByState
	@StateId INT
AS
BEGIN
	SET NOCOUNT ON;
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

	SELECT
		CYM.CityId,
		CYM.StateId,
		CYM.CityName
	FROM dbo.tblCityMaster CYM
	WHERE CYM.StateId = @StateId
	  AND CYM.IsActive = 1
	ORDER BY CYM.CityName;
END;
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Location_GetByPincode')
	DROP PROCEDURE dbo.USP_Location_GetByPincode;
GO

/*-----------------------------------------------------------------------------------------------------
	NAME            : USP_Location_GetByPincode
	DESCRIPTION     : Returns Country, State and City for a given pincode.
	REMARKS         : Used to auto-populate location fields from pincode.

	HISTORY
	Created By      : Pinkesh Patel
	Created On      : 03-Aug-2026
------------------------------------------------------------------------------------------------------*/
CREATE PROCEDURE dbo.USP_Location_GetByPincode
	@Pincode NVARCHAR(10)
AS
BEGIN
	SET NOCOUNT ON;
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

	SELECT TOP (1)
		PM.Pincode,
		CM.CountryId,
		CM.CountryName,
		SM.StateId,
		SM.StateName,
		CYM.CityId,
		CYM.CityName
	FROM dbo.tblPincodeMaster PM
	INNER JOIN dbo.tblCityMaster CYM ON CYM.CityId = PM.CityId AND CYM.IsActive = 1
	INNER JOIN dbo.tblStateMaster SM ON SM.StateId = CYM.StateId AND SM.IsActive = 1
	INNER JOIN dbo.tblCountryMaster CM ON CM.CountryId = SM.CountryId AND CM.IsActive = 1
	WHERE PM.Pincode = @Pincode
	  AND PM.IsActive = 1;
END;
GO
