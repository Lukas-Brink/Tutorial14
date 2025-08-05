USE [master]
GO


CREATE DATABASE [ClubDB]
GO

USE [ClubDB]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ClubMembership](
	[ID] INT IDENTITY(1,1) NOT NULL,
	[Name] NVARCHAR(100) NOT NULL,
	[ClubName] NVARCHAR(50) NOT NULL,
	[Age] INT NOT NULL,
	[Fee] DECIMAL(18, 2) NOT NULL,
 CONSTRAINT [PK_ClubMembership] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (
	PAD_INDEX = OFF, 
	STATISTICS_NORECOMPUTE = OFF, 
	IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, 
	ALLOW_PAGE_LOCKS = ON
) ON [PRIMARY]
) ON [PRIMARY]
GO


SET IDENTITY_INSERT [dbo].[ClubMembership] ON 

INSERT [dbo].[ClubMembership] ([ID], [Name], [ClubName], [Age], [Fee]) VALUES (1, N'John Smith', N'Chess Club', 25, 100.00)
INSERT [dbo].[ClubMembership] ([ID], [Name], [ClubName], [Age], [Fee]) VALUES (2, N'Susan Jones', N'Book Club', 30, 75.50)
INSERT [dbo].[ClubMembership] ([ID], [Name], [ClubName], [Age], [Fee]) VALUES (3, N'Michael Lee', N'Fitness Club', 22, 120.00)
INSERT [dbo].[ClubMembership] ([ID], [Name], [ClubName], [Age], [Fee]) VALUES (4, N'Linda Carter', N'Art Club', 28, 95.00)

SET IDENTITY_INSERT [dbo].[ClubMembership] OFF
GO


USE [master]
GO
ALTER DATABASE [ClubDB] SET READ_WRITE
GO
