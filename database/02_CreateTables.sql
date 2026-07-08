-- Mission THRIVE - ARISE Registration Portal
-- Table creation script: Registration and RegistrationEngagement

USE [MissionThriveArise];
GO

IF OBJECT_ID(N'dbo.RegistrationEngagement', N'U') IS NOT NULL
    DROP TABLE dbo.RegistrationEngagement;
GO

IF OBJECT_ID(N'dbo.Registration', N'U') IS NOT NULL
    DROP TABLE dbo.Registration;
GO

CREATE TABLE dbo.Registration
(
    RegistrationId       BIGINT IDENTITY(1,1) NOT NULL,
    FullName             NVARCHAR(200)        NOT NULL,
    MobileNumber         VARCHAR(20)          NOT NULL,
    WhatsAppNumber       VARCHAR(20)          NULL,
    EmailAddress         VARCHAR(250)         NOT NULL,
    Occupation           NVARCHAR(200)        NOT NULL,
    OccupationOther      NVARCHAR(200)        NULL,
    ReferralSource       NVARCHAR(200)        NOT NULL,
    ReferralSourceOther  NVARCHAR(200)        NULL,
    ReferralPerson       NVARCHAR(200)        NULL,
    ReferralPersonMobile VARCHAR(20)          NULL,
    ConsentGiven         BIT                  NOT NULL,
    CreatedDate          DATETIME             NOT NULL CONSTRAINT DF_Registration_CreatedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_Registration PRIMARY KEY CLUSTERED (RegistrationId),
    CONSTRAINT UQ_Registration_MobileNumber UNIQUE (MobileNumber),
    CONSTRAINT UQ_Registration_EmailAddress UNIQUE (EmailAddress),
    CONSTRAINT CK_Registration_ConsentGiven CHECK (ConsentGiven = 1)
);
GO

CREATE TABLE dbo.RegistrationEngagement
(
    RegistrationEngagementId BIGINT IDENTITY(1,1) NOT NULL,
    RegistrationId           BIGINT               NOT NULL,
    EngagementType           NVARCHAR(200)        NOT NULL,
    EngagementOther          NVARCHAR(200)        NULL,

    CONSTRAINT PK_RegistrationEngagement PRIMARY KEY CLUSTERED (RegistrationEngagementId),
    CONSTRAINT FK_RegistrationEngagement_Registration FOREIGN KEY (RegistrationId)
        REFERENCES dbo.Registration (RegistrationId)
        ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX IX_RegistrationEngagement_RegistrationId
    ON dbo.RegistrationEngagement (RegistrationId);
GO

CREATE NONCLUSTERED INDEX IX_Registration_CreatedDate
    ON dbo.Registration (CreatedDate DESC);
GO
