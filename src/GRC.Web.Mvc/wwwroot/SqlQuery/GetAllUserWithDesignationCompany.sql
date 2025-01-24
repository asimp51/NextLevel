USE [NLDB]
GO

/****** Object:  StoredProcedure [dbo].[GetAllUserWithDesignationCompany]    Script Date: 1/23/2025 9:28:31 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- ============================================= 
-- Author: <Author,,Name> 
-- Create date: <Create Date,,> 
-- Description: <Description,,> 
-- ============================================= 
CREATE PROCEDURE [dbo].[GetAllUserWithDesignationCompany]
    -- Add the parameters for the stored procedure here
    @ParentOrganizationUnitIds NVARCHAR(MAX) -- Comma-separated string of OrganizationUnitIds
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    -- Split the comma-separated string into a table of values
    ;WITH Split AS (
        SELECT value AS ParentOrganizationUnitIds
        FROM STRING_SPLIT(@ParentOrganizationUnitIds, ',')
    )
    
    -- Select query to get users with designation for the provided OrganizationUnitIds
    SELECT o.DesignationTitle AS Designation, 
           CONCAT(u.Name, ' ', u.Surname) AS FullName, 
           u.Id, 
           u.ActivateLogin, 
           u.ProfilePictureId
    FROM AbpUsers AS u
    INNER JOIN LTDesignations AS o 
        ON o.Id = u.DesignationId
    INNER JOIN Split AS s
        ON u.ParentOrganizationUnitId = CAST(s.ParentOrganizationUnitIds AS BIGINT)
    WHERE u.IsDeleted = 0 
    AND u.ParentOrganizationUnitId IN (SELECT ParentOrganizationUnitIds FROM Split)
    GROUP BY o.DesignationTitle, u.Name, u.Surname, u.Id, u.ActivateLogin, u.ProfilePictureId
END

GO


