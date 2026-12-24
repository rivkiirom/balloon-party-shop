CREATE TABLE [dbo].[Person] (
    [Id]        NVARCHAR (9)  NOT NULL PRIMARY KEY,
    [FirstName] NVARCHAR (50) NOT NULL,
    [LastName]  NVARCHAR (50) NOT NULL,
    [Gmail]     NVARCHAR (50) NOT NULL,
    [Phone]     NVARCHAR (50) NOT NULL,
    [Address]   NVARCHAR (50) NOT NULL,
    [City]      NVARCHAR (50) NOT NULL,
    [Password]  NVARCHAR (200) NOT NULL,
);
CREATE TABLE [dbo].[Worker] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [PersonId]     NVARCHAR (9)  NOT NULL,
    [Role]         NVARCHAR (50) NOT NULL,
    [Hour]         FLOAT (53)    NOT NULL,
    [Bonus]        FLOAT (53)    NOT NULL,
    [Salary]       FLOAT (53)    NOT NULL,
    [SalaryOfHour] FLOAT (53)    NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Worker_ToPerson] FOREIGN KEY ([PersonId]) REFERENCES [dbo].[Person] ([Id])
);

CREATE TABLE [dbo].[Customer] (
    [Id]           INT     PRIMARY KEY      IDENTITY (1, 1) NOT NULL,
    [PersonID] NVARCHAR (9) NOT NULL,
    [ClubNumber] NVARCHAR (9) NOT NULL,
    [Credits]    INT          NOT NULL,
    [BirthDate]  DATETIME     NOT NULL,
    CONSTRAINT [FK_Customer_ToPerson] FOREIGN KEY ([PersonID]) REFERENCES [dbo].[Person] ([Id])
);

CREATE TABLE [dbo].[Orders] (
    [ID]              INT    PRIMARY KEY       IDENTITY (1, 1) NOT NULL,
    [CustomerID]      INT  NOT NULL,
    [IsSent]          BIT           NOT NULL,
    [Address]         NVARCHAR (50) NOT NULL,
    [City]            NVARCHAR (50) NOT NULL,
        CONSTRAINT [FK_Orders_ToCustomr] FOREIGN KEY ([CustomerID]) REFERENCES [dbo].[Customer] ([Id])

);


CREATE TABLE [dbo].[ProductsTypes]
(
    [ID] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductType] VARCHAR(15) NOT NULL,

);

CREATE TABLE [dbo].[Product] (
    [ID] INT       PRIMARY KEY IDENTITY (1, 1) NOT NULL,
    [Size]            FLOAT (53) NOT NULL,
    [Price]           FLOAT (53) NOT NULL,
    [ProductTypeID] INT NOT NULL,
    CONSTRAINT [FK_ProductToProductsTypes] FOREIGN KEY ([ProductTypeID]) REFERENCES [ProductsTypes]([ID])
);

CREATE TABLE [dbo].[OrdersDetails]
(
	[ID] INT NOT NULL PRIMARY KEY IDENTITY, 
    [OrderID] INT NOT NULL, 
    [ProductID] INT NOT NULL, 
    [Amount] INT NOT NULL, 
    CONSTRAINT [FK_OrdersDetails_ToProduct] FOREIGN KEY ([ProductID]) REFERENCES [Product]([ID]), 
    CONSTRAINT [FK_OrdersDetails_ToOrder] FOREIGN KEY ([OrderID]) REFERENCES [Orders]([Id])
);
CREATE TABLE [dbo].[BalloonDesigner]
(
    [ID] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductID] INT NOT NULL, 
    [Description] VARCHAR(50) NOT NULL, 
    [EventType] VARCHAR(50) NOT NULL, 
    CONSTRAINT [FK_BalloonDesigner_ToProduct] FOREIGN KEY ([ProductID]) REFERENCES [Product]([ID]), 
);

CREATE TABLE [dbo].[Balloon] (
    [ID]     INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductID] INT NOT NULL,
    [Color]        VARCHAR (50) NOT NULL,
    [UnitsInStock] INT          NOT NULL,
    CONSTRAINT [FK_Balloon_ToProducts] FOREIGN KEY ([ProductID]) REFERENCES [Product]([ID])
);

CREATE TABLE [dbo].[BalloonDesignerDetails]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1), 
    [BalloonDdesignerID] INT NOT NULL, 
    [BalloonID] INT NOT NULL, 
    [Amount] INT NOT NULL, 
    CONSTRAINT [FK_BalloonDesignerDetails_ToBalloon] FOREIGN KEY ([BalloonID]) REFERENCES [Balloon]([ID]), 
    CONSTRAINT [FK_BalloonDesignerDetails_ToBalloonDdesigner] FOREIGN KEY ( [BalloonDdesignerID] ) REFERENCES [BalloonDesigner]([ID]),
);
CREATE TABLE [dbo].[Customer] (
    [Id]         INT          IDENTITY (1, 1) NOT NULL,
    [PersonID]   NVARCHAR (9) NOT NULL,
    [ClubNumber] NVARCHAR (9) NULL,
    [Credits]    INT          NULL,
    [BirthDate]  DATETIME     NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Customer_ToPerson] FOREIGN KEY ([PersonID]) REFERENCES [dbo].[Person] ([Id])
);

