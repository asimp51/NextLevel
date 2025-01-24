USE [NLDB]
GO

/****** Object:  StoredProcedure [dbo].[GetAllUserWithDepartmentCompany]    Script Date: 1/23/2025 9:26:50 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetAllUserWithDepartmentCompany]
    @ParentOrganizationUnitIds NVARCHAR(MAX)
	
AS
BEGIN
    SET NOCOUNT ON;

    -- Split the input string into individual OrganizationUnitIds
    WITH Split AS (
        SELECT value AS ParentOrganizationUnitId
        FROM STRING_SPLIT(@ParentOrganizationUnitIds, ',')
    )

    -- Select query to get users with department for the provided OrganizationUnitIds
    SELECT 
        o.DisplayName AS Department, 
        CONCAT(u.Name, ' ', u.Surname) AS FullName, 
        u.Id, 
        u.ActivateLogin, 
        u.ProfilePictureId
    FROM 
        AbpUsers AS u
    INNER JOIN 
        AbpOrganizationUnits AS o ON o.ParentId = u.ParentOrganizationUnitId
    INNER JOIN 
        Split AS s ON u.ParentOrganizationUnitId = CAST(s.ParentOrganizationUnitId AS BIGINT)
    WHERE 
        u.IsDeleted = 0 and  u.ParentOrganizationUnitId = CAST(s.ParentOrganizationUnitId AS BIGINT)
    GROUP BY 
        o.DisplayName, u.Name, u.Surname, u.Id, u.ActivateLogin, u.ProfilePictureId;
END;
 
GO


