-- Mission THRIVE - ARISE Registration Portal
-- Database creation script

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'MissionThriveArise')
BEGIN
    CREATE DATABASE [MissionThriveArise];
END
GO
