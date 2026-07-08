-- Mission THRIVE - ARISE Registration Portal
-- Adds the optional ReferralPersonMobile column to an existing Registration table.
-- Safe to run repeatedly (idempotent).

USE [MissionThriveArise];
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'ReferralPersonMobile'
      AND Object_ID = Object_ID(N'dbo.Registration')
)
BEGIN
    ALTER TABLE dbo.Registration
        ADD ReferralPersonMobile VARCHAR(20) NULL;
END
GO
