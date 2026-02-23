USE [master]
GO
/****** Object:  Database [WC.EDMS]    Script Date: 2/23/2026 7:43:18 PM ******/
CREATE DATABASE [WC.EDMS]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'WC.EDMS', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\WC.EDMS.mdf' , SIZE = 73728KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'WC.EDMS_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\WC.EDMS_log.ldf' , SIZE = 401408KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO
ALTER DATABASE [WC.EDMS] SET COMPATIBILITY_LEVEL = 150
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [WC.EDMS].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [WC.EDMS] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [WC.EDMS] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [WC.EDMS] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [WC.EDMS] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [WC.EDMS] SET ARITHABORT OFF 
GO
ALTER DATABASE [WC.EDMS] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [WC.EDMS] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [WC.EDMS] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [WC.EDMS] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [WC.EDMS] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [WC.EDMS] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [WC.EDMS] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [WC.EDMS] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [WC.EDMS] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [WC.EDMS] SET  DISABLE_BROKER 
GO
ALTER DATABASE [WC.EDMS] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [WC.EDMS] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [WC.EDMS] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [WC.EDMS] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [WC.EDMS] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [WC.EDMS] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [WC.EDMS] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [WC.EDMS] SET RECOVERY FULL 
GO
ALTER DATABASE [WC.EDMS] SET  MULTI_USER 
GO
ALTER DATABASE [WC.EDMS] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [WC.EDMS] SET DB_CHAINING OFF 
GO
ALTER DATABASE [WC.EDMS] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [WC.EDMS] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [WC.EDMS] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [WC.EDMS] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'WC.EDMS', N'ON'
GO
ALTER DATABASE [WC.EDMS] SET QUERY_STORE = OFF
GO
USE [WC.EDMS]
GO
/****** Object:  Schema [HangFire]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE SCHEMA [HangFire]
GO
/****** Object:  Table [dbo].[UserRoles]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserRoles](
	[UserRoleId] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[RoleID] [int] NOT NULL,
	[BusinessUnitID] [int] NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[CreatedAt] [datetime] NULL,
	[UpdatedBy] [int] NOT NULL,
	[UpdatedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[UserRoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Roles]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[RoleID] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [nvarchar](100) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[RoleMoniker] [nvarchar](10) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RoleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[EmployeeId] [varchar](50) NOT NULL,
	[FirstName] [nvarchar](150) NOT NULL,
	[LastName] [nvarchar](150) NOT NULL,
	[Email] [nvarchar](255) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedOn] [datetime] NOT NULL,
	[ModifiedOn] [datetime] NOT NULL,
	[CreatedBy] [int] NULL,
	[ModifiedBy] [int] NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Tier] [nvarchar](100) NULL,
	[Entity] [varchar](100) NULL,
	[Location] [varchar](50) NULL,
	[Competency] [varchar](50) NULL,
	[SuperCoach] [nvarchar](100) NULL,
	[CoSuperCoach] [nvarchar](100) NULL,
	[DOJ] [datetime] NULL,
	[BirthDate] [datetime] NULL,
	[Designation] [varchar](50) NULL,
	[BusinessUnit] [varchar](50) NULL,
 CONSTRAINT [PK__Users__1788CC4C1E1AA322] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Users_EmployeeId] UNIQUE NONCLUSTERED 
(
	[EmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[VW_QRMG_USERS]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[VW_QRMG_USERS]
AS
SELECT DISTINCT u.Email
FROM UserRoles ur
JOIN Roles r ON r.RoleID = ur.RoleID
JOIN Users u ON u.UserId = ur.UserID
WHERE r.RoleMoniker = 'QRMG'
AND u.Email IS NOT NULL and u.IsActive = 1 and ur.IsActive = 1;
GO
/****** Object:  Table [dbo].[BusinessUnits]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BusinessUnits](
	[BusinessUnitId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[BusinessUnitId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[VW_QRMG_USERS_BU]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[VW_QRMG_USERS_BU]
AS
SELECT q.Email, bu.BusinessUnitID
FROM
(SELECT DISTINCT u.Email
FROM UserRoles ur JOIN Roles r
ON r.RoleID = ur.RoleID JOIN Users u
ON u.UserId = ur.UserID WHERE r.RoleMoniker = 'QRMG'
AND u.Email IS NOT NULL AND u.IsActive = 1 AND ur.IsActive = 1) q
CROSS JOIN BusinessUnits bu;
GO
/****** Object:  View [dbo].[VW_RQ_USERS]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[VW_RQ_USERS]
AS
SELECT
  distinct  ur.UserRoleId,
    ur.UserID,
    ur.RoleID,
    ur.BusinessUnitID,
    u.Email,
    ur.IsActive
FROM UserRoles ur
JOIN Users u
    ON u.UserID = ur.UserID WHERE
    ur.IsActive = 1
    AND u.IsActive = 1
    AND ur.RoleID = 5
    AND ur.BusinessUnitID IS NOT NULL;
GO
/****** Object:  Table [dbo].[JobMembers]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobMembers](
	[JobMemberID] [int] IDENTITY(1,1) NOT NULL,
	[JobID] [int] NOT NULL,
	[UserID] [int] NOT NULL,
	[RoleID] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[BusinessUnitID] [int] NULL,
	[Remark] [nvarchar](255) NULL,
	[CreatedBy] [int] NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
	[UpdatedBy] [int] NULL,
	[UpdatedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[JobMemberID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Documents]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Documents](
	[DocumentID] [int] IDENTITY(1,1) NOT NULL,
	[JobID] [int] NOT NULL,
	[SectionID] [int] NOT NULL,
	[SubsectionID] [int] NULL,
	[Remark] [nvarchar](500) NULL,
	[FileName] [nvarchar](255) NULL,
	[RelativeFolderURL] [nvarchar](1000) NULL,
	[UploadedBy] [int] NOT NULL,
	[UploadedAt] [datetime] NULL,
	[IsDeleted] [bit] NULL,
	[DeletedBy] [int] NULL,
	[DeletedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[DocumentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Comments]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Comments](
	[CommentID] [int] IDENTITY(1,1) NOT NULL,
	[JobID] [int] NOT NULL,
	[SectionID] [int] NOT NULL,
	[ParentCommentID] [int] NULL,
	[CommentText] [nvarchar](max) NULL,
	[CreatedBy] [int] NOT NULL,
	[CreatedAt] [datetime] NULL,
	[IsResolved] [bit] NULL,
	[IsActive] [bit] NOT NULL,
	[IsEdited] [bit] NOT NULL,
	[UpdatedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[CommentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SignOffs]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SignOffs](
	[SignOffID] [int] IDENTITY(1,1) NOT NULL,
	[JobID] [int] NOT NULL,
	[SectionID] [int] NOT NULL,
	[SignedBy] [int] NOT NULL,
	[RoleID] [int] NOT NULL,
	[SignedAt] [datetime] NULL,
	[Type] [nvarchar](20) NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SignOffID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DocumentSections]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DocumentSections](
	[SectionID] [int] IDENTITY(1,1) NOT NULL,
	[SectionName] [nvarchar](100) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IsMandatory] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SectionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Jobs]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Jobs](
	[JobID] [int] IDENTITY(1,1) NOT NULL,
	[ErpJobId] [varchar](20) NULL,
	[JobCode] [nvarchar](50) NOT NULL,
	[JobName] [nvarchar](100) NOT NULL,
	[BusinessUnitID] [int] NOT NULL,
	[Location] [nvarchar](100) NULL,
	[ClientName] [nvarchar](255) NULL,
	[Solution] [nvarchar](255) NULL,
	[CreatedAt] [datetime] NULL,
	[UpdatedAt] [datetime] NULL,
	[ERPStatus] [nvarchar](10) NOT NULL,
	[Status] [int] NOT NULL,
	[IsHistorical] [bit] NOT NULL,
	[DraftDeliverableDate] [datetime] NULL,
	[FinalDeliverableDate] [datetime] NULL,
	[Offering] [nvarchar](500) NULL,
	[BudgetedHours] [decimal](10, 2) NULL,
	[StartDate] [datetime2](7) NULL,
	[EndDate] [datetime2](7) NULL,
	[EnquiryNumber] [nvarchar](50) NULL,
	[JobFee] [int] NULL,
	[ActualHours] [decimal](10, 2) NULL,
	[IsSharepointStructureCreated] [bit] NULL,
	[IsReopened] [bit] NOT NULL,
	[InterimBilling] [decimal](10, 2) NULL,
	[FinalBilling] [decimal](10, 2) NULL,
 CONSTRAINT [PK__Jobs__056690E2C71571F8] PRIMARY KEY CLUSTERED 
(
	[JobID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Jobs__ErpJobId] UNIQUE NONCLUSTERED 
(
	[ErpJobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[VW_JobRoleRemainingSections]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     VIEW [dbo].[VW_JobRoleRemainingSections]
AS
WITH JobEQR AS (
    -- Jobs where EQR exists
SELECT DISTINCT JobID FROM JobMembers
WHERE RoleID = 4 AND IsActive = 1),

-- EP Sections

EP_Sections AS (
SELECT j.JobID, ds.SectionID FROM Jobs j
JOIN DocumentSections ds ON ds.IsActive = 1
AND ds.SectionID not in ( '10') --,'1')
LEFT JOIN JobEQR eqr
ON eqr.JobID = j.JobID WHERE NOT (ds.SectionID = 4 AND eqr.JobID IS NULL)),


-- Mandatory sections (EL & EQR)

MandatorySections AS (
SELECT j.JobID, ds.SectionID FROM Jobs j
JOIN DocumentSections ds
ON ds.IsActive = 1 AND ds.IsMandatory = 1
AND ds.SectionID not in ('10') -- ,'1')
LEFT JOIN JobEQR eqr
ON eqr.JobID = j.JobID
WHERE NOT (ds.SectionID = 4 AND eqr.JobID IS NULL)),


-- Activity-based sections (EL & EQR)

ActivitySections AS (
SELECT DISTINCT j.JobID, ds.SectionID
FROM Jobs j JOIN DocumentSections ds
ON ds.IsActive = 1
AND ds.IsMandatory = 0 AND ds.SectionID not in ('10') --,'1')
LEFT JOIN JobEQR eqr ON eqr.JobID = j.JobID
WHERE NOT (ds.SectionID = 4 AND eqr.JobID IS NULL)
AND (EXISTS (
                SELECT 1
                FROM [WC.EDMS].dbo.SignOffs so
                WHERE so.JobID = j.JobID
                  AND so.SectionID = ds.SectionID
				  AND so.RoleID = 4
                  AND so.IsActive = 1)
            OR EXISTS (
                SELECT 1
                FROM Documents d
                WHERE d.JobID = j.JobID
                  AND d.SectionID = ds.SectionID
                  AND d.IsDeleted = 0)
            OR EXISTS (
                SELECT 1
                FROM Comments c
                WHERE c.JobID = j.JobID
                  AND c.SectionID = ds.SectionID
				  and IsActive = 1))),


-- EL & EQR Sections Combined

EL_EQR_Sections AS (
SELECT JobID, SectionID FROM MandatorySections
UNION
SELECT JobID, SectionID FROM ActivitySections),


-- Total Sections Per Role

TotalSectionsPerRole AS (
    -- EP
SELECT JobID, 1 AS RoleID, COUNT(*) AS TotalSections
FROM EP_Sections GROUP BY JobID

UNION ALL

    -- EL
SELECT JobID, 2 AS RoleID, COUNT(*) AS TotalSections
FROM EL_EQR_Sections GROUP BY JobID

UNION ALL

    -- EQR (only if EQR exists)
SELECT e.JobID, 4 AS RoleID, COUNT(*) AS TotalSections
FROM EL_EQR_Sections e JOIN JobEQR eqr
ON eqr.JobID = e.JobID GROUP BY e.JobID),


-- Signed Sections

SignedSections AS (
SELECT so.JobID,
so.RoleID, COUNT(DISTINCT so.SectionID) AS SignedCount
FROM [WC.EDMS].dbo.SignOffs so
LEFT JOIN JobEQR eqr
ON eqr.JobID = so.JobID
WHERE so.IsActive = 1
AND so.SectionID NOT IN ('10') -- ,'1')
AND so.RoleID IN (1, 2, 4)
AND NOT (so.RoleID = 1 AND so.SectionID = 4 AND eqr.JobID IS NULL)
GROUP BY so.JobID, so.RoleID)



-- Final Output

SELECT
    j.JobID,

    -- EP Remaining
ISNULL(t1.TotalSections - s1.SignedCount, t1.TotalSections) AS EP_Remaining,

    -- EL Remaining
ISNULL(t2.TotalSections - s2.SignedCount, t2.TotalSections) AS EL_Remaining,

    -- EQR Remaining
CASE
    WHEN eqr.JobID IS NULL THEN 0
    ELSE ISNULL(t4.TotalSections - s4.SignedCount, t4.TotalSections)
END AS EQR_Remaining

FROM Jobs j
LEFT JOIN JobEQR eqr ON eqr.JobID = j.JobID
LEFT JOIN TotalSectionsPerRole t1 ON j.JobID = t1.JobID AND t1.RoleID = 1
LEFT JOIN TotalSectionsPerRole t2 ON j.JobID = t2.JobID AND t2.RoleID = 2
LEFT JOIN TotalSectionsPerRole t4 ON j.JobID = t4.JobID AND t4.RoleID = 4
LEFT JOIN SignedSections s1 ON j.JobID = s1.JobID AND s1.RoleID = 1
LEFT JOIN SignedSections s2 ON j.JobID = s2.JobID AND s2.RoleID = 2
LEFT JOIN SignedSections s4 ON j.JobID = s4.JobID AND s4.RoleID = 4;
GO
/****** Object:  View [dbo].[VW_RQ_USERS_BRIDGE]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   VIEW [dbo].[VW_RQ_USERS_BRIDGE] AS
SELECT DISTINCT UserID, BusinessUnitID
FROM UserRoles
WHERE IsActive = 1 AND RoleID = 5 AND BusinessUnitID IS NOT NULL;
GO
/****** Object:  Table [dbo].[AdminAuditLogGuidanceContent]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AdminAuditLogGuidanceContent](
	[AuditLogId] [int] IDENTITY(1,1) NOT NULL,
	[BusinessUnitId] [int] NULL,
	[SectionId] [int] NULL,
	[OldDescription] [nvarchar](max) NULL,
	[NewDescription] [nvarchar](max) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[ModifiedAt] [datetime2](7) NULL,
	[ModifiedBy] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[AuditLogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AdminAuditLogUsers]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AdminAuditLogUsers](
	[AdminAuditLogId] [bigint] IDENTITY(1,1) NOT NULL,
	[BusinessUnitId] [int] NULL,
	[MemberUserId] [int] NOT NULL,
	[ActionTypeId] [int] NOT NULL,
	[PerformedByUserId] [int] NOT NULL,
	[MemberRoleId] [int] NULL,
	[Remarks] [nvarchar](500) NULL,
	[CreatedAt] [datetime] NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[ModifiedBy] [int] NULL,
	[ModifiedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[AdminAuditLogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AdminAuditLogUsersActionType]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AdminAuditLogUsersActionType](
	[ActionTypeId] [int] IDENTITY(1,1) NOT NULL,
	[Action] [nvarchar](50) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[Description] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[ActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Action] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ArchivedJobReopenRequestAuditLogs]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ArchivedJobReopenRequestAuditLogs](
	[AuditLogId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [int] NOT NULL,
	[PerformedByUserId] [int] NOT NULL,
	[Remark] [nvarchar](100) NOT NULL,
	[Timestamp] [datetime] NOT NULL,
	[RoleId] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[AuditLogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AuditActionType]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AuditActionType](
	[ActionTypeId] [int] IDENTITY(1,1) NOT NULL,
	[Action] [nvarchar](50) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[Description] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[ActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Action] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AuditLog]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AuditLog](
	[AuditId] [bigint] IDENTITY(1,1) NOT NULL,
	[JobId] [int] NOT NULL,
	[SectionId] [int] NULL,
	[DocumentId] [int] NULL,
	[ActionTypeId] [int] NOT NULL,
	[PerformedByUserId] [int] NOT NULL,
	[UserRoleId] [int] NOT NULL,
	[ActionTimestamp] [datetime2](7) NOT NULL,
	[Remarks] [nvarchar](500) NULL,
 CONSTRAINT [PK__AuditLog__A17F239848A87CF5] PRIMARY KEY CLUSTERED 
(
	[AuditId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DeliverableInterimSectionSignOffs]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DeliverableInterimSectionSignOffs](
	[SignOffID] [int] IDENTITY(1,1) NOT NULL,
	[JobID] [int] NOT NULL,
	[SectionID] [int] NOT NULL,
	[DocumentID] [int] NOT NULL,
	[SignedBy] [int] NOT NULL,
	[RoleID] [int] NOT NULL,
	[SignedAt] [datetime] NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SignOffID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DMSRepositories]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DMSRepositories](
	[DMSId] [int] IDENTITY(1,1) NOT NULL,
	[DMSNumber] [nvarchar](20) NULL,
	[JobID] [int] NOT NULL,
	[CreatedAt] [datetime] NULL,
	[ArchivedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[DMSId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DocumentSubsections]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DocumentSubsections](
	[SubsectionID] [int] IDENTITY(1,1) NOT NULL,
	[SectionID] [int] NOT NULL,
	[RelativeUrlForUpload] [nvarchar](1000) NOT NULL,
	[SubsectionName] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SubsectionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EmployeeSyncFailure]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EmployeeSyncFailure](
	[EmployeeSyncFailureId] [int] IDENTITY(1,1) NOT NULL,
	[EmployeeId] [varchar](50) NOT NULL,
	[FailureReason] [nvarchar](200) NOT NULL,
	[Timestamp] [datetime] NULL,
 CONSTRAINT [PK_EmployeeSyncFailure] PRIMARY KEY CLUSTERED 
(
	[EmployeeSyncFailureId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GuidanceContent]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GuidanceContent](
	[GuidanceID] [int] IDENTITY(1,1) NOT NULL,
	[BusinessUnitID] [int] NOT NULL,
	[SectionID] [int] NOT NULL,
	[Content] [nvarchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[CreatedAt] [datetime] NULL,
	[UpdatedBy] [int] NOT NULL,
	[UpdatedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[GuidanceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HistoricalJobs]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HistoricalJobs](
	[HistoricalJobId] [int] IDENTITY(1,1) NOT NULL,
	[JobCode] [nvarchar](50) NOT NULL,
	[JobName] [nvarchar](300) NOT NULL,
	[BusinessUnitID] [varchar](50) NULL,
	[ClientName] [nvarchar](255) NULL,
	[Solution] [nvarchar](255) NULL,
	[CreatedAt] [datetime] NULL,
	[UpdatedAt] [datetime] NULL,
	[ERPStatus] [nvarchar](10) NOT NULL,
	[Offering] [nvarchar](500) NULL,
	[BudgetedHours] [decimal](10, 2) NULL,
	[StartDate] [datetime2](7) NULL,
	[EndDate] [datetime2](7) NULL,
	[EnquiryNumber] [nvarchar](50) NULL,
	[JobFee] [int] NULL,
	[ActualHours] [decimal](10, 2) NULL,
	[EP_ID] [varchar](50) NULL,
	[EP_Name] [nvarchar](255) NULL,
	[EP_Actual_Hours] [decimal](10, 2) NULL,
	[EL_ID] [varchar](50) NULL,
	[EL_Name] [nvarchar](255) NULL,
	[EL_Actual_Hours] [decimal](10, 2) NULL,
	[EQR_ID] [varchar](50) NULL,
	[EQR_Name] [nvarchar](255) NULL,
	[EQR_Actual_Hours] [decimal](10, 2) NULL,
	[JobId] [varchar](20) NULL,
	[IsDmsCreated] [bit] NOT NULL,
	[LocationID] [varchar](50) NULL,
	[Location] [varchar](100) NULL,
	[LocationSub] [varchar](150) NULL,
	[ClientID] [varchar](50) NULL,
	[BUName] [varchar](200) NULL,
	[OfferingID] [varchar](50) NULL,
	[OfferingName] [varchar](200) NULL,
	[SolutionID] [varchar](50) NULL,
	[ET_ACTUAL_HOURS] [decimal](18, 2) NULL,
	[T_DAYS] [int] NULL,
	[InterimBilling] [decimal](10, 2) NULL,
	[FinalBilling] [decimal](10, 2) NULL,
 CONSTRAINT [PK__Jobs__056690E2C71571F9] PRIMARY KEY CLUSTERED 
(
	[HistoricalJobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__HistoricalJobs__JobId] UNIQUE NONCLUSTERED 
(
	[JobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HistoricalJobsBkp]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HistoricalJobsBkp](
	[HistoricalJobId] [int] IDENTITY(1,1) NOT NULL,
	[JobCode] [nvarchar](50) NOT NULL,
	[JobName] [nvarchar](300) NOT NULL,
	[BusinessUnitID] [varchar](50) NULL,
	[ClientName] [nvarchar](255) NULL,
	[Solution] [nvarchar](255) NULL,
	[CreatedAt] [datetime] NULL,
	[UpdatedAt] [datetime] NULL,
	[ERPStatus] [nvarchar](10) NOT NULL,
	[Offering] [nvarchar](500) NULL,
	[BudgetedHours] [decimal](10, 2) NULL,
	[StartDate] [datetime2](7) NULL,
	[EndDate] [datetime2](7) NULL,
	[EnquiryNumber] [nvarchar](50) NULL,
	[JobFee] [int] NULL,
	[ActualHours] [decimal](10, 2) NULL,
	[EP_ID] [varchar](50) NULL,
	[EP_Name] [nvarchar](255) NULL,
	[EP_Actual_Hours] [decimal](10, 2) NULL,
	[EL_ID] [varchar](50) NULL,
	[EL_Name] [nvarchar](255) NULL,
	[EL_Actual_Hours] [decimal](10, 2) NULL,
	[EQR_ID] [varchar](50) NULL,
	[EQR_Name] [nvarchar](255) NULL,
	[EQR_Actual_Hours] [decimal](10, 2) NULL,
	[JobId] [varchar](20) NULL,
	[IsDmsCreated] [bit] NOT NULL,
	[LocationID] [varchar](50) NULL,
	[Location] [varchar](100) NULL,
	[LocationSub] [varchar](150) NULL,
	[ClientID] [varchar](50) NULL,
	[BUName] [varchar](200) NULL,
	[OfferingID] [varchar](50) NULL,
	[OfferingName] [varchar](200) NULL,
	[SolutionID] [varchar](50) NULL,
	[ET_ACTUAL_HOURS] [decimal](18, 2) NULL,
	[T_DAYS] [int] NULL,
	[InterimBilling] [decimal](10, 2) NULL,
	[FinalBilling] [decimal](10, 2) NULL,
 CONSTRAINT [PK__Jobs__Test] PRIMARY KEY CLUSTERED 
(
	[HistoricalJobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__HistoricalJobs__JobId1] UNIQUE NONCLUSTERED 
(
	[JobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobEmployeeTimesheetDetails]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobEmployeeTimesheetDetails](
	[JobEmployeeTimesheetDetailsId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [int] NOT NULL,
	[UserId] [int] NOT NULL,
	[RoleId] [int] NOT NULL,
	[ActualHours] [decimal](18, 2) NOT NULL,
	[UpdatedAt] [datetime] NULL,
	[CreatedAt] [datetime] NULL,
 CONSTRAINT [PK__JobEmplo__AD88046401FAD6CB] PRIMARY KEY CLUSTERED 
(
	[JobEmployeeTimesheetDetailsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobReopenActionTypes]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobReopenActionTypes](
	[JobReopenActionTypeId] [smallint] IDENTITY(1,1) NOT NULL,
	[ActionName] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[JobReopenActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobReopenRequests]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobReopenRequests](
	[JobReopenRequestId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [int] NOT NULL,
	[ReopenReason] [nvarchar](250) NOT NULL,
	[JobReopenActionTypeId] [smallint] NOT NULL,
	[RejectionReason] [nvarchar](250) NULL,
	[CreatedAt] [datetime] NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[CreatedByRoleId] [int] NOT NULL,
	[ModifiedAt] [datetime] NULL,
	[ModifiedBy] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[JobReopenRequestId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobSectionMappings]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobSectionMappings](
	[JobSectionId] [int] IDENTITY(1,1) NOT NULL,
	[JobID] [int] NOT NULL,
	[SectionID] [int] NOT NULL,
	[RelativeUrlForUpload] [nvarchar](1000) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[CreatedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[JobSectionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobStatus]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobStatus](
	[JobStatusId] [int] IDENTITY(1,1) NOT NULL,
	[JobStatusName] [nvarchar](100) NOT NULL,
	[CreatedOn] [datetime] NOT NULL,
	[CreatedBy] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[JobStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobStatusHistoryAuditLogs]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobStatusHistoryAuditLogs](
	[JobStatusHistoryAuditLogId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [int] NOT NULL,
	[JobStatusId] [int] NOT NULL,
	[PerformedByUserId] [int] NOT NULL,
	[Remark] [nvarchar](100) NOT NULL,
	[Timestamp] [datetime] NOT NULL,
	[RoleId] [int] NOT NULL,
	[ReopenedApprovalBy] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[JobStatusHistoryAuditLogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobSyncFailureLog]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobSyncFailureLog](
	[JobSyncFailureLogId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [varchar](50) NOT NULL,
	[JobCode] [nvarchar](50) NOT NULL,
	[Reason] [varchar](200) NOT NULL,
	[IsJobCommit] [bit] NULL,
	[IsJobMemberCommit] [bit] NULL,
	[IsSharepointSynced] [bit] NULL,
	[CreatedAt] [datetime] NULL,
 CONSTRAINT [PK_JobSyncFailureLog] PRIMARY KEY CLUSTERED 
(
	[JobSyncFailureLogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JobSyncSuccessLog]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JobSyncSuccessLog](
	[JobSyncSuccessLogId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [varchar](50) NOT NULL,
	[JobCode] [nvarchar](50) NOT NULL,
	[IsJobCommit] [bit] NOT NULL,
	[IsJobMemberCommit] [bit] NOT NULL,
	[IsSharepointSynced] [bit] NOT NULL,
	[DmsNumber] [varchar](50) NOT NULL,
	[CreatedAt] [datetime] NULL,
 CONSTRAINT [PK_JobSyncSuccessLog] PRIMARY KEY CLUSTERED 
(
	[JobSyncSuccessLogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LeaderAssignments]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LeaderAssignments](
	[LeaderAssignmentID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[RoleID] [int] NOT NULL,
	[BusinessUnitID] [int] NULL,
	[AssignedBy] [int] NOT NULL,
	[AssignedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[LeaderAssignmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Notifications]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Notifications](
	[NotificationID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[Message] [nvarchar](500) NULL,
	[Type] [nvarchar](50) NULL,
	[IsRead] [bit] NULL,
	[CreatedAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[NotificationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ReOpenDecisionEmail]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReOpenDecisionEmail](
	[ReOpenDecisionEmailId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [int] NOT NULL,
	[Expiry] [datetime] NOT NULL,
	[EncryptedToken] [nvarchar](500) NOT NULL,
 CONSTRAINT [PK_ReOpenDecisionEmail] PRIMARY KEY CLUSTERED 
(
	[ReOpenDecisionEmailId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RoleSyncHistory]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RoleSyncHistory](
	[RoleSyncHistoryID] [int] IDENTITY(1,1) NOT NULL,
	[JobID] [int] NOT NULL,
	[JobELUserID] [int] NOT NULL,
	[RoleID] [int] NOT NULL,
	[ActionTypeID] [int] NOT NULL,
	[OldEmployeeID] [varchar](50) NULL,
	[NewEmployeeID] [varchar](50) NULL,
	[ReasonID] [int] NULL,
	[PerformedByUserID] [int] NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[ModifiedAt] [datetime2](7) NULL,
	[ModifiedBy] [int] NULL,
	[TransferStatus] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RoleSyncHistoryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TeamAccessActionType]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TeamAccessActionType](
	[ActionTypeId] [int] IDENTITY(1,1) NOT NULL,
	[Action] [nvarchar](50) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[Description] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[ActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Action] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TeamAccessAuditLog]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TeamAccessAuditLog](
	[AuditId] [bigint] IDENTITY(1,1) NOT NULL,
	[JobId] [int] NOT NULL,
	[MemberUserId] [int] NOT NULL,
	[ActionTypeId] [int] NOT NULL,
	[PerformedByUserId] [int] NOT NULL,
	[UserRoleId] [int] NOT NULL,
	[ActionTimeStamp] [datetime2](7) NOT NULL,
	[Remarks] [nvarchar](500) NULL,
	[JobMemberId] [int] NOT NULL,
 CONSTRAINT [PK__TeamAcce__A17F23983F18DD5A] PRIMARY KEY CLUSTERED 
(
	[AuditId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TimeSheetSyncLog]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TimeSheetSyncLog](
	[TimeSheetSyncLogId] [int] IDENTITY(1,1) NOT NULL,
	[JobId] [varchar](50) NOT NULL,
	[FailureReason] [varchar](500) NOT NULL,
	[Exception] [nvarchar](500) NULL,
	[TimeStamp] [datetime] NULL,
 CONSTRAINT [PK_TimeSheetSyncLog] PRIMARY KEY CLUSTERED 
(
	[TimeSheetSyncLogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TORReason]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TORReason](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[ReasonName] [varchar](100) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[AggregatedCounter]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[AggregatedCounter](
	[Key] [nvarchar](100) NOT NULL,
	[Value] [bigint] NOT NULL,
	[ExpireAt] [datetime] NULL,
 CONSTRAINT [PK_HangFire_CounterAggregated] PRIMARY KEY CLUSTERED 
(
	[Key] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[Counter]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[Counter](
	[Key] [nvarchar](100) NOT NULL,
	[Value] [int] NOT NULL,
	[ExpireAt] [datetime] NULL,
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
 CONSTRAINT [PK_HangFire_Counter] PRIMARY KEY CLUSTERED 
(
	[Key] ASC,
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[Hash]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[Hash](
	[Key] [nvarchar](100) NOT NULL,
	[Field] [nvarchar](100) NOT NULL,
	[Value] [nvarchar](max) NULL,
	[ExpireAt] [datetime2](7) NULL,
 CONSTRAINT [PK_HangFire_Hash] PRIMARY KEY CLUSTERED 
(
	[Key] ASC,
	[Field] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = ON, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[Job]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[Job](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[StateId] [bigint] NULL,
	[StateName] [nvarchar](20) NULL,
	[InvocationData] [nvarchar](max) NOT NULL,
	[Arguments] [nvarchar](max) NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
	[ExpireAt] [datetime] NULL,
 CONSTRAINT [PK_HangFire_Job] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[JobParameter]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[JobParameter](
	[JobId] [bigint] NOT NULL,
	[Name] [nvarchar](40) NOT NULL,
	[Value] [nvarchar](max) NULL,
 CONSTRAINT [PK_HangFire_JobParameter] PRIMARY KEY CLUSTERED 
(
	[JobId] ASC,
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[JobQueue]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[JobQueue](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[JobId] [bigint] NOT NULL,
	[Queue] [nvarchar](50) NOT NULL,
	[FetchedAt] [datetime] NULL,
 CONSTRAINT [PK_HangFire_JobQueue] PRIMARY KEY CLUSTERED 
(
	[Queue] ASC,
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[List]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[List](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[Key] [nvarchar](100) NOT NULL,
	[Value] [nvarchar](max) NULL,
	[ExpireAt] [datetime] NULL,
 CONSTRAINT [PK_HangFire_List] PRIMARY KEY CLUSTERED 
(
	[Key] ASC,
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[Schema]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[Schema](
	[Version] [int] NOT NULL,
 CONSTRAINT [PK_HangFire_Schema] PRIMARY KEY CLUSTERED 
(
	[Version] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[Server]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[Server](
	[Id] [nvarchar](200) NOT NULL,
	[Data] [nvarchar](max) NULL,
	[LastHeartbeat] [datetime] NOT NULL,
 CONSTRAINT [PK_HangFire_Server] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[Set]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[Set](
	[Key] [nvarchar](100) NOT NULL,
	[Score] [float] NOT NULL,
	[Value] [nvarchar](256) NOT NULL,
	[ExpireAt] [datetime] NULL,
 CONSTRAINT [PK_HangFire_Set] PRIMARY KEY CLUSTERED 
(
	[Key] ASC,
	[Value] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = ON, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [HangFire].[State]    Script Date: 2/23/2026 7:43:20 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [HangFire].[State](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[JobId] [bigint] NOT NULL,
	[Name] [nvarchar](20) NOT NULL,
	[Reason] [nvarchar](100) NULL,
	[CreatedAt] [datetime] NOT NULL,
	[Data] [nvarchar](max) NULL,
 CONSTRAINT [PK_HangFire_State] PRIMARY KEY CLUSTERED 
(
	[JobId] ASC,
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogGuidance_BusinessUnitId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogGuidance_BusinessUnitId] ON [dbo].[AdminAuditLogGuidanceContent]
(
	[BusinessUnitId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogGuidance_CreatedAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogGuidance_CreatedAt] ON [dbo].[AdminAuditLogGuidanceContent]
(
	[CreatedAt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogGuidance_SectionId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogGuidance_SectionId] ON [dbo].[AdminAuditLogGuidanceContent]
(
	[SectionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogUsers_ActionTypeId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogUsers_ActionTypeId] ON [dbo].[AdminAuditLogUsers]
(
	[ActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogUsers_BusinessUnitId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogUsers_BusinessUnitId] ON [dbo].[AdminAuditLogUsers]
(
	[BusinessUnitId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogUsers_CreatedAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogUsers_CreatedAt] ON [dbo].[AdminAuditLogUsers]
(
	[CreatedAt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogUsers_MemberUserId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogUsers_MemberUserId] ON [dbo].[AdminAuditLogUsers]
(
	[MemberUserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AdminAuditLogUsers_PerformedByUserId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AdminAuditLogUsers_PerformedByUserId] ON [dbo].[AdminAuditLogUsers]
(
	[PerformedByUserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AuditLog_ActionTypeId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AuditLog_ActionTypeId] ON [dbo].[AuditLog]
(
	[ActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AuditLog_DocumentId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AuditLog_DocumentId] ON [dbo].[AuditLog]
(
	[DocumentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AuditLog_JobId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AuditLog_JobId] ON [dbo].[AuditLog]
(
	[JobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AuditLog_PerformedByUserId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AuditLog_PerformedByUserId] ON [dbo].[AuditLog]
(
	[PerformedByUserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AuditLog_SectionId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AuditLog_SectionId] ON [dbo].[AuditLog]
(
	[SectionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AuditLog_Timestamp]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AuditLog_Timestamp] ON [dbo].[AuditLog]
(
	[ActionTimestamp] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AuditLog_UserRoleId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_AuditLog_UserRoleId] ON [dbo].[AuditLog]
(
	[UserRoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_HistoricalJobs_JobId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HistoricalJobs_JobId] ON [dbo].[HistoricalJobs]
(
	[JobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_JobMembers_RoleID_UserID_JobID]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_JobMembers_RoleID_UserID_JobID] ON [dbo].[JobMembers]
(
	[RoleID] ASC,
	[UserID] ASC,
	[JobID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Jobs_ErpJobId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_Jobs_ErpJobId] ON [dbo].[Jobs]
(
	[ErpJobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_JobStatusHistoryAuditLogs_JobId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_JobStatusHistoryAuditLogs_JobId] ON [dbo].[JobStatusHistoryAuditLogs]
(
	[JobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_JobStatusHistoryAuditLogs_JobStatusId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_JobStatusHistoryAuditLogs_JobStatusId] ON [dbo].[JobStatusHistoryAuditLogs]
(
	[JobStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_JobStatusHistoryAuditLogs_Timestamp_JobStatusId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_JobStatusHistoryAuditLogs_Timestamp_JobStatusId] ON [dbo].[JobStatusHistoryAuditLogs]
(
	[Timestamp] ASC,
	[JobStatusId] ASC
)
INCLUDE([JobId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_ReOpenDecisionEmail_EncryptedToken]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_ReOpenDecisionEmail_EncryptedToken] ON [dbo].[ReOpenDecisionEmail]
(
	[EncryptedToken] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TeamAccessAudit_ActionDateTime]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_TeamAccessAudit_ActionDateTime] ON [dbo].[TeamAccessAuditLog]
(
	[ActionTimeStamp] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TeamAccessAudit_ActionTypeId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_TeamAccessAudit_ActionTypeId] ON [dbo].[TeamAccessAuditLog]
(
	[ActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TeamAccessAudit_JobCode]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_TeamAccessAudit_JobCode] ON [dbo].[TeamAccessAuditLog]
(
	[JobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TeamAccessAudit_MemberUserId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_TeamAccessAudit_MemberUserId] ON [dbo].[TeamAccessAuditLog]
(
	[MemberUserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TeamAccessAudit_PerformedByUserId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_TeamAccessAudit_PerformedByUserId] ON [dbo].[TeamAccessAuditLog]
(
	[PerformedByUserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TeamAccessAudit_UserRoleId]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_TeamAccessAudit_UserRoleId] ON [dbo].[TeamAccessAuditLog]
(
	[UserRoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_HangFire_AggregatedCounter_ExpireAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_AggregatedCounter_ExpireAt] ON [HangFire].[AggregatedCounter]
(
	[ExpireAt] ASC
)
WHERE ([ExpireAt] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_HangFire_Hash_ExpireAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_Hash_ExpireAt] ON [HangFire].[Hash]
(
	[ExpireAt] ASC
)
WHERE ([ExpireAt] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_HangFire_Job_ExpireAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_Job_ExpireAt] ON [HangFire].[Job]
(
	[ExpireAt] ASC
)
INCLUDE([StateName]) 
WHERE ([ExpireAt] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_HangFire_Job_StateName]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_Job_StateName] ON [HangFire].[Job]
(
	[StateName] ASC
)
WHERE ([StateName] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_HangFire_List_ExpireAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_List_ExpireAt] ON [HangFire].[List]
(
	[ExpireAt] ASC
)
WHERE ([ExpireAt] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_HangFire_Server_LastHeartbeat]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_Server_LastHeartbeat] ON [HangFire].[Server]
(
	[LastHeartbeat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_HangFire_Set_ExpireAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_Set_ExpireAt] ON [HangFire].[Set]
(
	[ExpireAt] ASC
)
WHERE ([ExpireAt] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_HangFire_Set_Score]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_Set_Score] ON [HangFire].[Set]
(
	[Key] ASC,
	[Score] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_HangFire_State_CreatedAt]    Script Date: 2/23/2026 7:43:20 PM ******/
CREATE NONCLUSTERED INDEX [IX_HangFire_State_CreatedAt] ON [HangFire].[State]
(
	[CreatedAt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[AdminAuditLogUsers] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[AdminAuditLogUsers] ADD  DEFAULT (getdate()) FOR [ModifiedAt]
GO
ALTER TABLE [dbo].[AdminAuditLogUsersActionType] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[AuditActionType] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[AuditLog] ADD  CONSTRAINT [DF__AuditLog__Action__589C25F3]  DEFAULT (sysutcdatetime()) FOR [ActionTimestamp]
GO
ALTER TABLE [dbo].[Comments] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Comments] ADD  DEFAULT ((0)) FOR [IsResolved]
GO
ALTER TABLE [dbo].[Comments] ADD  CONSTRAINT [DF_Comments_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Comments] ADD  CONSTRAINT [DF_Comments_IsEdited]  DEFAULT ((0)) FOR [IsEdited]
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs] ADD  DEFAULT (getdate()) FOR [SignedAt]
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[DMSRepositories] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Documents] ADD  DEFAULT (getdate()) FOR [UploadedAt]
GO
ALTER TABLE [dbo].[Documents] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[DocumentSections] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[DocumentSections] ADD  DEFAULT ((1)) FOR [IsMandatory]
GO
ALTER TABLE [dbo].[GuidanceContent] ADD  DEFAULT ((0)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GuidanceContent] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[GuidanceContent] ADD  DEFAULT (getdate()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[HistoricalJobs] ADD  CONSTRAINT [DF_HistoricalJobs_IsDmsCreated]  DEFAULT ((0)) FOR [IsDmsCreated]
GO
ALTER TABLE [dbo].[HistoricalJobsBkp] ADD  DEFAULT ((0)) FOR [IsDmsCreated]
GO
ALTER TABLE [dbo].[JobMembers] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[JobMembers] ADD  CONSTRAINT [DF_JobMembers_CreatedBy]  DEFAULT ((1)) FOR [CreatedBy]
GO
ALTER TABLE [dbo].[JobMembers] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[JobMembers] ADD  DEFAULT (getdate()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[Jobs] ADD  CONSTRAINT [DF__Jobs__CreatedAt__27F8EE98]  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Jobs] ADD  CONSTRAINT [DF_Jobs_IsSharepointStructureCreated]  DEFAULT ((0)) FOR [IsSharepointStructureCreated]
GO
ALTER TABLE [dbo].[Jobs] ADD  CONSTRAINT [DF__Jobs__IsReopened__00750D23]  DEFAULT ((0)) FOR [IsReopened]
GO
ALTER TABLE [dbo].[JobSectionMappings] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[JobStatus] ADD  CONSTRAINT [DF_JobStatus_CreatedAt]  DEFAULT (getdate()) FOR [CreatedOn]
GO
ALTER TABLE [dbo].[LeaderAssignments] ADD  DEFAULT (getdate()) FOR [AssignedAt]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT ((0)) FOR [IsRead]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Roles] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[RoleSyncHistory] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RoleSyncHistory] ADD  DEFAULT ((0)) FOR [TransferStatus]
GO
ALTER TABLE [dbo].[SignOffs] ADD  DEFAULT (getdate()) FOR [SignedAt]
GO
ALTER TABLE [dbo].[SignOffs] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[TeamAccessActionType] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[TeamAccessAuditLog] ADD  CONSTRAINT [DF__TeamAcces__Actio__6D9742D9]  DEFAULT (getutcdate()) FOR [ActionTimeStamp]
GO
ALTER TABLE [dbo].[TORReason] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[TORReason] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[UserRoles] ADD  DEFAULT ((0)) FOR [IsActive]
GO
ALTER TABLE [dbo].[UserRoles] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[UserRoles] ADD  DEFAULT (getdate()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__IsActive__0D7A0286]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__CreatedOn__14270015]  DEFAULT (getdate()) FOR [CreatedOn]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__ModifiedO__151B244E]  DEFAULT (getdate()) FOR [ModifiedOn]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__Name__50FB042B]  DEFAULT ('') FOR [Name]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__Tier__51EF2864]  DEFAULT ('') FOR [Tier]
GO
ALTER TABLE [dbo].[AdminAuditLogGuidanceContent]  WITH CHECK ADD  CONSTRAINT [FK_AdminAuditLogGuidance_BusinessUnit] FOREIGN KEY([BusinessUnitId])
REFERENCES [dbo].[BusinessUnits] ([BusinessUnitId])
GO
ALTER TABLE [dbo].[AdminAuditLogGuidanceContent] CHECK CONSTRAINT [FK_AdminAuditLogGuidance_BusinessUnit]
GO
ALTER TABLE [dbo].[AdminAuditLogGuidanceContent]  WITH CHECK ADD  CONSTRAINT [FK_AdminAuditLogGuidance_Section] FOREIGN KEY([SectionId])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[AdminAuditLogGuidanceContent] CHECK CONSTRAINT [FK_AdminAuditLogGuidance_Section]
GO
ALTER TABLE [dbo].[AdminAuditLogUsers]  WITH CHECK ADD  CONSTRAINT [FK_AdminAuditLogUsers_ActionType] FOREIGN KEY([ActionTypeId])
REFERENCES [dbo].[AdminAuditLogUsersActionType] ([ActionTypeId])
GO
ALTER TABLE [dbo].[AdminAuditLogUsers] CHECK CONSTRAINT [FK_AdminAuditLogUsers_ActionType]
GO
ALTER TABLE [dbo].[AdminAuditLogUsers]  WITH CHECK ADD  CONSTRAINT [FK_AdminAuditLogUsers_BusinessUnit] FOREIGN KEY([BusinessUnitId])
REFERENCES [dbo].[BusinessUnits] ([BusinessUnitId])
GO
ALTER TABLE [dbo].[AdminAuditLogUsers] CHECK CONSTRAINT [FK_AdminAuditLogUsers_BusinessUnit]
GO
ALTER TABLE [dbo].[AdminAuditLogUsers]  WITH CHECK ADD  CONSTRAINT [FK_AdminAuditLogUsers_MemberUser] FOREIGN KEY([MemberUserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[AdminAuditLogUsers] CHECK CONSTRAINT [FK_AdminAuditLogUsers_MemberUser]
GO
ALTER TABLE [dbo].[AdminAuditLogUsers]  WITH CHECK ADD  CONSTRAINT [FK_AdminAuditLogUsers_PerformedBy] FOREIGN KEY([PerformedByUserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[AdminAuditLogUsers] CHECK CONSTRAINT [FK_AdminAuditLogUsers_PerformedBy]
GO
ALTER TABLE [dbo].[AdminAuditLogUsers]  WITH CHECK ADD  CONSTRAINT [FK_AdminAuditLogUsers_Role] FOREIGN KEY([MemberRoleId])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[AdminAuditLogUsers] CHECK CONSTRAINT [FK_AdminAuditLogUsers_Role]
GO
ALTER TABLE [dbo].[ArchivedJobReopenRequestAuditLogs]  WITH CHECK ADD  CONSTRAINT [FK_ArchivedJobReopenRequestAuditLogs_Jobs] FOREIGN KEY([JobId])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[ArchivedJobReopenRequestAuditLogs] CHECK CONSTRAINT [FK_ArchivedJobReopenRequestAuditLogs_Jobs]
GO
ALTER TABLE [dbo].[AuditLog]  WITH CHECK ADD  CONSTRAINT [FK_AuditLog_ActionType] FOREIGN KEY([ActionTypeId])
REFERENCES [dbo].[AuditActionType] ([ActionTypeId])
GO
ALTER TABLE [dbo].[AuditLog] CHECK CONSTRAINT [FK_AuditLog_ActionType]
GO
ALTER TABLE [dbo].[AuditLog]  WITH CHECK ADD  CONSTRAINT [FK_AuditLog_Job] FOREIGN KEY([JobId])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[AuditLog] CHECK CONSTRAINT [FK_AuditLog_Job]
GO
ALTER TABLE [dbo].[AuditLog]  WITH CHECK ADD  CONSTRAINT [FK_AuditLog_PerformedBy] FOREIGN KEY([PerformedByUserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[AuditLog] CHECK CONSTRAINT [FK_AuditLog_PerformedBy]
GO
ALTER TABLE [dbo].[AuditLog]  WITH CHECK ADD  CONSTRAINT [FK_AuditLog_Section] FOREIGN KEY([SectionId])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[AuditLog] CHECK CONSTRAINT [FK_AuditLog_Section]
GO
ALTER TABLE [dbo].[AuditLog]  WITH CHECK ADD  CONSTRAINT [FK_AuditLog_UserRole] FOREIGN KEY([UserRoleId])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[AuditLog] CHECK CONSTRAINT [FK_AuditLog_UserRole]
GO
ALTER TABLE [dbo].[Comments]  WITH CHECK ADD  CONSTRAINT [FK__Comments__Create__467D75B8] FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[Comments] CHECK CONSTRAINT [FK__Comments__Create__467D75B8]
GO
ALTER TABLE [dbo].[Comments]  WITH CHECK ADD  CONSTRAINT [FK__Comments__JobID__43A1090D] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[Comments] CHECK CONSTRAINT [FK__Comments__JobID__43A1090D]
GO
ALTER TABLE [dbo].[Comments]  WITH CHECK ADD FOREIGN KEY([ParentCommentID])
REFERENCES [dbo].[Comments] ([CommentID])
GO
ALTER TABLE [dbo].[Comments]  WITH CHECK ADD FOREIGN KEY([SectionID])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs]  WITH CHECK ADD  CONSTRAINT [FK_DISSO_DocumentID] FOREIGN KEY([DocumentID])
REFERENCES [dbo].[Documents] ([DocumentID])
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs] CHECK CONSTRAINT [FK_DISSO_DocumentID]
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs]  WITH CHECK ADD  CONSTRAINT [FK_DISSO_JobID] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs] CHECK CONSTRAINT [FK_DISSO_JobID]
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs]  WITH CHECK ADD  CONSTRAINT [FK_DISSO_RoleID] FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs] CHECK CONSTRAINT [FK_DISSO_RoleID]
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs]  WITH CHECK ADD  CONSTRAINT [FK_DISSO_SectionID] FOREIGN KEY([SectionID])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs] CHECK CONSTRAINT [FK_DISSO_SectionID]
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs]  WITH CHECK ADD  CONSTRAINT [FK_DISSO_SignedBy] FOREIGN KEY([SignedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[DeliverableInterimSectionSignOffs] CHECK CONSTRAINT [FK_DISSO_SignedBy]
GO
ALTER TABLE [dbo].[DMSRepositories]  WITH CHECK ADD  CONSTRAINT [FK_DMSRepositories_Jobs] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[DMSRepositories] CHECK CONSTRAINT [FK_DMSRepositories_Jobs]
GO
ALTER TABLE [dbo].[Documents]  WITH CHECK ADD  CONSTRAINT [FK__Documents__Delet__40C49C62] FOREIGN KEY([DeletedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[Documents] CHECK CONSTRAINT [FK__Documents__Delet__40C49C62]
GO
ALTER TABLE [dbo].[Documents]  WITH CHECK ADD  CONSTRAINT [FK__Documents__JobID__3B0BC30C] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[Documents] CHECK CONSTRAINT [FK__Documents__JobID__3B0BC30C]
GO
ALTER TABLE [dbo].[Documents]  WITH CHECK ADD FOREIGN KEY([SectionID])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[Documents]  WITH CHECK ADD FOREIGN KEY([SubsectionID])
REFERENCES [dbo].[DocumentSubsections] ([SubsectionID])
GO
ALTER TABLE [dbo].[Documents]  WITH CHECK ADD  CONSTRAINT [FK__Documents__Uploa__3DE82FB7] FOREIGN KEY([UploadedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[Documents] CHECK CONSTRAINT [FK__Documents__Uploa__3DE82FB7]
GO
ALTER TABLE [dbo].[DocumentSubsections]  WITH CHECK ADD FOREIGN KEY([SectionID])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[GuidanceContent]  WITH CHECK ADD FOREIGN KEY([BusinessUnitID])
REFERENCES [dbo].[BusinessUnits] ([BusinessUnitId])
GO
ALTER TABLE [dbo].[GuidanceContent]  WITH CHECK ADD  CONSTRAINT [FK__GuidanceC__Creat__719CDDE7] FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[GuidanceContent] CHECK CONSTRAINT [FK__GuidanceC__Creat__719CDDE7]
GO
ALTER TABLE [dbo].[GuidanceContent]  WITH CHECK ADD FOREIGN KEY([SectionID])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[GuidanceContent]  WITH CHECK ADD  CONSTRAINT [FK__GuidanceC__Updat__73852659] FOREIGN KEY([UpdatedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[GuidanceContent] CHECK CONSTRAINT [FK__GuidanceC__Updat__73852659]
GO
ALTER TABLE [dbo].[JobEmployeeTimesheetDetails]  WITH CHECK ADD  CONSTRAINT [FK__JobEmploy__JobId__405A880E] FOREIGN KEY([JobId])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[JobEmployeeTimesheetDetails] CHECK CONSTRAINT [FK__JobEmploy__JobId__405A880E]
GO
ALTER TABLE [dbo].[JobEmployeeTimesheetDetails]  WITH CHECK ADD  CONSTRAINT [FK__JobEmploy__RoleI__414EAC47] FOREIGN KEY([RoleId])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[JobEmployeeTimesheetDetails] CHECK CONSTRAINT [FK__JobEmploy__RoleI__414EAC47]
GO
ALTER TABLE [dbo].[JobEmployeeTimesheetDetails]  WITH CHECK ADD  CONSTRAINT [FK__JobEmploy__UserId__405A880E] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[JobEmployeeTimesheetDetails] CHECK CONSTRAINT [FK__JobEmploy__UserId__405A880E]
GO
ALTER TABLE [dbo].[JobMembers]  WITH CHECK ADD  CONSTRAINT [FK__JobMember__JobID__2CBDA3B5] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[JobMembers] CHECK CONSTRAINT [FK__JobMember__JobID__2CBDA3B5]
GO
ALTER TABLE [dbo].[JobMembers]  WITH CHECK ADD FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[JobMembers]  WITH CHECK ADD  CONSTRAINT [FK__JobMember__UserI__2DB1C7EE] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[JobMembers] CHECK CONSTRAINT [FK__JobMember__UserI__2DB1C7EE]
GO
ALTER TABLE [dbo].[JobMembers]  WITH CHECK ADD  CONSTRAINT [FK_JobMembers_CreatedBy] FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[JobMembers] CHECK CONSTRAINT [FK_JobMembers_CreatedBy]
GO
ALTER TABLE [dbo].[JobMembers]  WITH CHECK ADD  CONSTRAINT [FK_JobMembers_UpdatedBy] FOREIGN KEY([UpdatedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[JobMembers] CHECK CONSTRAINT [FK_JobMembers_UpdatedBy]
GO
ALTER TABLE [dbo].[JobReopenRequests]  WITH CHECK ADD  CONSTRAINT [FK_JobReopenRequests_JobReopenActionTypes] FOREIGN KEY([JobReopenActionTypeId])
REFERENCES [dbo].[JobReopenActionTypes] ([JobReopenActionTypeId])
GO
ALTER TABLE [dbo].[JobReopenRequests] CHECK CONSTRAINT [FK_JobReopenRequests_JobReopenActionTypes]
GO
ALTER TABLE [dbo].[JobReopenRequests]  WITH CHECK ADD  CONSTRAINT [FK_JobReopenRequests_Jobs] FOREIGN KEY([JobId])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[JobReopenRequests] CHECK CONSTRAINT [FK_JobReopenRequests_Jobs]
GO
ALTER TABLE [dbo].[Jobs]  WITH CHECK ADD  CONSTRAINT [FK__Jobs__BusinessUn__2704CA5F] FOREIGN KEY([BusinessUnitID])
REFERENCES [dbo].[BusinessUnits] ([BusinessUnitId])
GO
ALTER TABLE [dbo].[Jobs] CHECK CONSTRAINT [FK__Jobs__BusinessUn__2704CA5F]
GO
ALTER TABLE [dbo].[Jobs]  WITH CHECK ADD  CONSTRAINT [FK__Jobs__Status__29E1370A] FOREIGN KEY([Status])
REFERENCES [dbo].[JobStatus] ([JobStatusId])
GO
ALTER TABLE [dbo].[Jobs] CHECK CONSTRAINT [FK__Jobs__Status__29E1370A]
GO
ALTER TABLE [dbo].[JobSectionMappings]  WITH CHECK ADD  CONSTRAINT [FK__JobSectio__JobID__36470DEF] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[JobSectionMappings] CHECK CONSTRAINT [FK__JobSectio__JobID__36470DEF]
GO
ALTER TABLE [dbo].[JobSectionMappings]  WITH CHECK ADD FOREIGN KEY([SectionID])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[JobStatusHistoryAuditLogs]  WITH CHECK ADD  CONSTRAINT [FK_JobStatusHistoryAuditLogs_Jobs] FOREIGN KEY([JobId])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[JobStatusHistoryAuditLogs] CHECK CONSTRAINT [FK_JobStatusHistoryAuditLogs_Jobs]
GO
ALTER TABLE [dbo].[JobStatusHistoryAuditLogs]  WITH CHECK ADD  CONSTRAINT [FK_JobStatusHistoryAuditLogs_JobStatus] FOREIGN KEY([JobStatusId])
REFERENCES [dbo].[JobStatus] ([JobStatusId])
GO
ALTER TABLE [dbo].[JobStatusHistoryAuditLogs] CHECK CONSTRAINT [FK_JobStatusHistoryAuditLogs_JobStatus]
GO
ALTER TABLE [dbo].[LeaderAssignments]  WITH CHECK ADD  CONSTRAINT [FK__LeaderAss__Assig__71D1E811] FOREIGN KEY([AssignedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[LeaderAssignments] CHECK CONSTRAINT [FK__LeaderAss__Assig__71D1E811]
GO
ALTER TABLE [dbo].[LeaderAssignments]  WITH CHECK ADD FOREIGN KEY([BusinessUnitID])
REFERENCES [dbo].[BusinessUnits] ([BusinessUnitId])
GO
ALTER TABLE [dbo].[LeaderAssignments]  WITH CHECK ADD FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[LeaderAssignments]  WITH CHECK ADD  CONSTRAINT [FK__LeaderAss__UserI__6EF57B66] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[LeaderAssignments] CHECK CONSTRAINT [FK__LeaderAss__UserI__6EF57B66]
GO
ALTER TABLE [dbo].[Notifications]  WITH CHECK ADD  CONSTRAINT [FK__Notificat__UserI__75A278F5] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[Notifications] CHECK CONSTRAINT [FK__Notificat__UserI__75A278F5]
GO
ALTER TABLE [dbo].[RoleSyncHistory]  WITH CHECK ADD  CONSTRAINT [FK_RoleSyncHistory_Jobs] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[RoleSyncHistory] CHECK CONSTRAINT [FK_RoleSyncHistory_Jobs]
GO
ALTER TABLE [dbo].[RoleSyncHistory]  WITH CHECK ADD  CONSTRAINT [FK_RoleSyncHistory_Roles] FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[RoleSyncHistory] CHECK CONSTRAINT [FK_RoleSyncHistory_Roles]
GO
ALTER TABLE [dbo].[RoleSyncHistory]  WITH CHECK ADD  CONSTRAINT [FK_RoleSyncHistory_TORReason_ReasonID] FOREIGN KEY([ReasonID])
REFERENCES [dbo].[TORReason] ([ID])
GO
ALTER TABLE [dbo].[RoleSyncHistory] CHECK CONSTRAINT [FK_RoleSyncHistory_TORReason_ReasonID]
GO
ALTER TABLE [dbo].[RoleSyncHistory]  WITH CHECK ADD  CONSTRAINT [FK_RoleSyncHistory_Users_JobEL] FOREIGN KEY([JobELUserID])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[RoleSyncHistory] CHECK CONSTRAINT [FK_RoleSyncHistory_Users_JobEL]
GO
ALTER TABLE [dbo].[SignOffs]  WITH CHECK ADD  CONSTRAINT [FK__SignOffs__JobID__4B422AD5] FOREIGN KEY([JobID])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[SignOffs] CHECK CONSTRAINT [FK__SignOffs__JobID__4B422AD5]
GO
ALTER TABLE [dbo].[SignOffs]  WITH CHECK ADD FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[SignOffs]  WITH CHECK ADD FOREIGN KEY([SectionID])
REFERENCES [dbo].[DocumentSections] ([SectionID])
GO
ALTER TABLE [dbo].[SignOffs]  WITH CHECK ADD  CONSTRAINT [FK__SignOffs__Signed__4D2A7347] FOREIGN KEY([SignedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[SignOffs] CHECK CONSTRAINT [FK__SignOffs__Signed__4D2A7347]
GO
ALTER TABLE [dbo].[TeamAccessAuditLog]  WITH CHECK ADD  CONSTRAINT [FK_TeamAccessAudit_ActionType] FOREIGN KEY([ActionTypeId])
REFERENCES [dbo].[TeamAccessActionType] ([ActionTypeId])
GO
ALTER TABLE [dbo].[TeamAccessAuditLog] CHECK CONSTRAINT [FK_TeamAccessAudit_ActionType]
GO
ALTER TABLE [dbo].[TeamAccessAuditLog]  WITH CHECK ADD  CONSTRAINT [FK_TeamAccessAudit_Job] FOREIGN KEY([JobId])
REFERENCES [dbo].[Jobs] ([JobID])
GO
ALTER TABLE [dbo].[TeamAccessAuditLog] CHECK CONSTRAINT [FK_TeamAccessAudit_Job]
GO
ALTER TABLE [dbo].[TeamAccessAuditLog]  WITH CHECK ADD  CONSTRAINT [FK_TeamAccessAudit_PerformedBy] FOREIGN KEY([PerformedByUserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[TeamAccessAuditLog] CHECK CONSTRAINT [FK_TeamAccessAudit_PerformedBy]
GO
ALTER TABLE [dbo].[TeamAccessAuditLog]  WITH CHECK ADD  CONSTRAINT [FK_TeamAccessAudit_UserRole] FOREIGN KEY([UserRoleId])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[TeamAccessAuditLog] CHECK CONSTRAINT [FK_TeamAccessAudit_UserRole]
GO
ALTER TABLE [dbo].[UserRoles]  WITH CHECK ADD  CONSTRAINT [FK__UserRoles__Creat__18B6AB08] FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[UserRoles] CHECK CONSTRAINT [FK__UserRoles__Creat__18B6AB08]
GO
ALTER TABLE [dbo].[UserRoles]  WITH CHECK ADD FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[UserRoles]  WITH CHECK ADD  CONSTRAINT [FK__UserRoles__Updat__1A9EF37A] FOREIGN KEY([UpdatedBy])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[UserRoles] CHECK CONSTRAINT [FK__UserRoles__Updat__1A9EF37A]
GO
ALTER TABLE [dbo].[UserRoles]  WITH CHECK ADD  CONSTRAINT [FK__UserRoles__UserI__15DA3E5D] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[UserRoles] CHECK CONSTRAINT [FK__UserRoles__UserI__15DA3E5D]
GO
ALTER TABLE [HangFire].[JobParameter]  WITH CHECK ADD  CONSTRAINT [FK_HangFire_JobParameter_Job] FOREIGN KEY([JobId])
REFERENCES [HangFire].[Job] ([Id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [HangFire].[JobParameter] CHECK CONSTRAINT [FK_HangFire_JobParameter_Job]
GO
ALTER TABLE [HangFire].[State]  WITH CHECK ADD  CONSTRAINT [FK_HangFire_State_Job] FOREIGN KEY([JobId])
REFERENCES [HangFire].[Job] ([Id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [HangFire].[State] CHECK CONSTRAINT [FK_HangFire_State_Job]
GO
ALTER TABLE [dbo].[SignOffs]  WITH NOCHECK ADD  CONSTRAINT [CK__SignOffs__Type__5006DFF2] CHECK  (([Type]='Supplement' OR [Type]='Section' OR [Type]='Final'))
GO
ALTER TABLE [dbo].[SignOffs] CHECK CONSTRAINT [CK__SignOffs__Type__5006DFF2]
GO
USE [master]
GO
ALTER DATABASE [WC.EDMS] SET  READ_WRITE 
GO
