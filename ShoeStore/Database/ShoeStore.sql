-- УП.01.04. Выполнить целиком в новом окне SSMS. Существующая база не изменяется.
USE [master];
SET NOCOUNT ON;
IF DB_ID(N'ShoeStore') IS NOT NULL
    THROW 51000, N'База ShoeStore уже существует. Скрипт остановлен без изменений.', 1;
EXEC(N'CREATE DATABASE [ShoeStore]');
-- Компиляция следующего пакета происходит только после создания базы.
EXEC sys.sp_executesql N'USE [ShoeStore];
SET XACT_ABORT ON;
BEGIN TRY
BEGIN TRANSACTION;

CREATE TABLE dbo.[Roles] (
    [RoleID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [RoleName] NVARCHAR(300) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Status] (
    [StatusID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StatusName] NVARCHAR(300) NOT NULL UNIQUE
);

CREATE TABLE dbo.[PickupPoints] (
    [PointID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Address] NVARCHAR(300) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Suppliers] (
    [SupplierID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [SupplierName] NVARCHAR(300) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Manufacturers] (
    [ManufacturerID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ManufacturerName] NVARCHAR(300) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Categories] (
    [CategoryID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [CategoryName] NVARCHAR(300) NOT NULL UNIQUE
);

CREATE TABLE dbo.[ProductTypes] (
    [TypeID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [TypeName] NVARCHAR(300) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Users] (
    [UserID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [RoleID] INT NOT NULL REFERENCES dbo.[Roles]([RoleID]),
    [FullName] NVARCHAR(200) NOT NULL,
    [Login] NVARCHAR(150) NOT NULL UNIQUE,
    [Password] NVARCHAR(150) NOT NULL
);

CREATE TABLE dbo.[Product] (
    [ProductID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Article] NVARCHAR(40) NOT NULL UNIQUE,
    [TypeID] INT NOT NULL REFERENCES dbo.[ProductTypes]([TypeID]),
    [Price] DECIMAL(12,2) NOT NULL CHECK (Price >= 0),
    [SupplierID] INT NOT NULL REFERENCES dbo.[Suppliers]([SupplierID]),
    [ManufacturerID] INT NOT NULL REFERENCES dbo.[Manufacturers]([ManufacturerID]),
    [CategoryID] INT NOT NULL REFERENCES dbo.[Categories]([CategoryID]),
    [Discount] INT NOT NULL DEFAULT 0 CHECK (Discount BETWEEN 0 AND 100),
    [Description] NVARCHAR(MAX) NULL,
    [Photo] NVARCHAR(500) NULL,
    [Unit] NVARCHAR(30) NOT NULL,
    [SizeRange] NVARCHAR(40) NOT NULL
);

CREATE TABLE dbo.[ProductStock] (
    [ProductID] INT NOT NULL REFERENCES dbo.[Product]([ProductID]) ON DELETE CASCADE,
    [ShoeSize] INT NOT NULL CHECK (ShoeSize > 0),
    [StockQuantity] INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    PRIMARY KEY (ProductID, ShoeSize)
);

CREATE TABLE dbo.[Orders] (
    [OrderID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OrderDate] DATE NOT NULL,
    [DeliveryDate] DATE NOT NULL,
    [PickupPointID] INT NOT NULL REFERENCES dbo.[PickupPoints]([PointID]),
    [UserID] INT NOT NULL REFERENCES dbo.[Users]([UserID]),
    [PickupCode] NVARCHAR(20) NOT NULL,
    [StatusID] INT NOT NULL REFERENCES dbo.[Status]([StatusID]),
    CHECK (DeliveryDate >= OrderDate)
);

CREATE TABLE dbo.[OrderItems] (
    [OrderID] INT NOT NULL REFERENCES dbo.[Orders]([OrderID]) ON DELETE CASCADE,
    [ProductID] INT NOT NULL REFERENCES dbo.[Product]([ProductID]),
    [Quantity] INT NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (OrderID, ProductID)
);

-- Учебные данные. Пароли из файла задания предназначены только для локальной демонстрации.
-- Заказ 7: дата 28.02.2025 взята из ShoeStoreImport.xlsx вместо несуществующей 30.02.2025.
-- Размеры в исходных заказах не указаны. Позиции связаны с моделью по ProductID.
SET IDENTITY_INSERT dbo.[Roles] ON;
INSERT INTO dbo.[Roles] ([RoleID], [RoleName]) VALUES
    (1, N''Администратор''),
    (2, N''Менеджер''),
    (3, N''Авторизированный клиент'');
SET IDENTITY_INSERT dbo.[Roles] OFF;

SET IDENTITY_INSERT dbo.[Status] ON;
INSERT INTO dbo.[Status] ([StatusID], [StatusName]) VALUES
    (1, N''Завершен''),
    (2, N''Новый'');
SET IDENTITY_INSERT dbo.[Status] OFF;

SET IDENTITY_INSERT dbo.[PickupPoints] ON;
INSERT INTO dbo.[PickupPoints] ([PointID], [Address]) VALUES
    (1, N''420151, г. Лесной, ул. Вишневая, 32''),
    (2, N''125061, г. Лесной, ул. Подгорная, 8''),
    (3, N''630370, г. Лесной, ул. Шоссейная, 24''),
    (4, N''400562, г. Лесной, ул. Зеленая, 32''),
    (5, N''614510, г. Лесной, ул. Маяковского, 47''),
    (6, N''410542, г. Лесной, ул. Светлая, 46''),
    (7, N''620839, г. Лесной, ул. Цветочная, 8''),
    (8, N''443890, г. Лесной, ул. Коммунистическая, 1''),
    (9, N''603379, г. Лесной, ул. Спортивная, 46''),
    (10, N''603721, г. Лесной, ул. Гоголя, 41''),
    (11, N''410172, г. Лесной, ул. Северная, 13''),
    (12, N''614611, г. Лесной, ул. Молодежная, 50''),
    (13, N''454311, г. Лесной, ул. Новая, 19''),
    (14, N''660007, г. Лесной, ул. Октябрьская, 19''),
    (15, N''603036, г. Лесной, ул. Садовая, 4''),
    (16, N''394060, г. Лесной, ул. Фрунзе, 43''),
    (17, N''410661, г. Лесной, ул. Школьная, 50''),
    (18, N''625590, г. Лесной, ул. Коммунистическая, 20''),
    (19, N''625683, г. Лесной, ул. 8 Марта''),
    (20, N''450983, г. Лесной, ул. Комсомольская, 26''),
    (21, N''394782, г. Лесной, ул. Чехова, 3''),
    (22, N''603002, г. Лесной, ул. Дзержинского, 28''),
    (23, N''450558, г. Лесной, ул. Набережная, 30''),
    (24, N''344288, г. Лесной, ул. Чехова, 1''),
    (25, N''614164, г. Лесной, ул. Степная, 30''),
    (26, N''394242, г. Лесной, ул. Коммунистическая, 43''),
    (27, N''660540, г. Лесной, ул. Солнечная, 25''),
    (28, N''125837, г. Лесной, ул. Шоссейная, 40''),
    (29, N''125703, г. Лесной, ул. Партизанская, 49''),
    (30, N''625283, г. Лесной, ул. Победы, 46''),
    (31, N''614753, г. Лесной, ул. Полевая, 35''),
    (32, N''426030, г. Лесной, ул. Маяковского, 44''),
    (33, N''450375, г. Лесной, ул. Клубная, 44''),
    (34, N''625560, г. Лесной, ул. Некрасова, 12''),
    (35, N''630201, г. Лесной, ул. Комсомольская, 17''),
    (36, N''190949, г. Лесной, ул. Мичурина, 26'');
SET IDENTITY_INSERT dbo.[PickupPoints] OFF;

SET IDENTITY_INSERT dbo.[Suppliers] ON;
INSERT INTO dbo.[Suppliers] ([SupplierID], [SupplierName]) VALUES
    (1, N''Kari''),
    (2, N''Обувь для вас'');
SET IDENTITY_INSERT dbo.[Suppliers] OFF;

SET IDENTITY_INSERT dbo.[Manufacturers] ON;
INSERT INTO dbo.[Manufacturers] ([ManufacturerID], [ManufacturerName]) VALUES
    (1, N''Kari''),
    (2, N''Marco Tozzi''),
    (3, N''Рос''),
    (4, N''Rieker''),
    (5, N''Alessio Nesca''),
    (6, N''CROSBY'');
SET IDENTITY_INSERT dbo.[Manufacturers] OFF;

SET IDENTITY_INSERT dbo.[Categories] ON;
INSERT INTO dbo.[Categories] ([CategoryID], [CategoryName]) VALUES
    (1, N''Женская обувь''),
    (2, N''Мужская обувь'');
SET IDENTITY_INSERT dbo.[Categories] OFF;

SET IDENTITY_INSERT dbo.[ProductTypes] ON;
INSERT INTO dbo.[ProductTypes] ([TypeID], [TypeName]) VALUES
    (1, N''Ботинки''),
    (2, N''Туфли''),
    (3, N''Полуботинки''),
    (4, N''Кроссовки''),
    (5, N''Кеды''),
    (6, N''Тапочки''),
    (7, N''Сапоги'');
SET IDENTITY_INSERT dbo.[ProductTypes] OFF;

SET IDENTITY_INSERT dbo.[Users] ON;
INSERT INTO dbo.[Users] ([UserID], [RoleID], [FullName], [Login], [Password]) VALUES
    (1, 1, N''Никифорова Весения Николаевна'', N''94d5ous@gmail.com'', N''uzWC67''),
    (2, 1, N''Сазонов Руслан Германович'', N''uth4iz@mail.com'', N''2L6KZG''),
    (3, 1, N''Одинцов Серафим Артёмович'', N''yzls62@outlook.com'', N''JlFRCZ''),
    (4, 2, N''Степанов Михаил Артёмович'', N''1diph5e@tutanota.com'', N''8ntwUp''),
    (5, 2, N''Ворсин Петр Евгеньевич'', N''tjde7c@yahoo.com'', N''YOyhfR''),
    (6, 2, N''Старикова Елена Павловна'', N''wpmrc3do@tutanota.com'', N''RSbvHv''),
    (7, 3, N''Михайлюк Анна Вячеславовна'', N''5d4zbu@tutanota.com'', N''rwVDh9''),
    (8, 3, N''Ситдикова Елена Анатольевна'', N''ptec8ym@yahoo.com'', N''LdNyos''),
    (9, 3, N''Ворсин Петр Евгеньевич'', N''1qz4kw@mail.com'', N''gynQMT''),
    (10, 3, N''Старикова Елена Павловна'', N''4np6se@mail.com'', N''AtnDjr'');
SET IDENTITY_INSERT dbo.[Users] OFF;

SET IDENTITY_INSERT dbo.[Product] ON;
INSERT INTO dbo.[Product] ([ProductID], [Article], [TypeID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [Description], [Photo], [Unit], [SizeRange]) VALUES
    (1, N''А112Т4'', 1, 4990, 1, 1, 1, 3, N''Женские Ботинки демисезонные kari'', N''1.jpg'', N''шт.'', N''36-41''),
    (2, N''F635R4'', 1, 3244, 2, 2, 1, 2, N''Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый'', N''2.jpg'', N''шт.'', N''36-41''),
    (3, N''H782T5'', 2, 4499, 1, 1, 2, 4, N''Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный'', N''3.jpg'', N''шт.'', N''40-45''),
    (4, N''G783F5'', 1, 5900, 1, 3, 2, 2, N''Мужские ботинки Рос-Обувь кожаные с натуральным мехом'', N''4.jpg'', N''шт.'', N''40-45''),
    (5, N''J384T6'', 1, 3800, 2, 4, 2, 2, N''B3430/14 Полуботинки мужские Rieker'', N''5.jpg'', N''шт.'', N''40-45''),
    (6, N''D572U8'', 4, 4100, 2, 3, 2, 3, N''129615-4 Кроссовки мужские'', N''6.jpg'', N''шт.'', N''40-45''),
    (7, N''F572H7'', 2, 2700, 1, 2, 1, 2, N''Туфли Marco Tozzi женские летние, размер 39, цвет черный'', N''7.jpg'', N''шт.'', N''36-41''),
    (8, N''D329H3'', 3, 1890, 2, 5, 1, 4, N''Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый'', N''8.jpg'', N''шт.'', N''36-41''),
    (9, N''B320R5'', 2, 4300, 1, 4, 1, 2, N''Туфли Rieker женские демисезонные, размер 41, цвет коричневый'', N''9.jpg'', N''шт.'', N''36-41''),
    (10, N''G432E4'', 2, 2800, 1, 1, 1, 3, N''Туфли kari женские TR-YR-413017, размер 37, цвет: черный'', N''10.jpg'', N''шт.'', N''36-41''),
    (11, N''S213E3'', 3, 2156, 2, 6, 2, 3, N''407700/01-01 Полуботинки мужские CROSBY'', NULL, N''шт.'', N''40-45''),
    (12, N''E482R4'', 3, 1800, 1, 1, 1, 2, N''Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный'', NULL, N''шт.'', N''36-41''),
    (13, N''S634B5'', 5, 5500, 2, 6, 2, 3, N''Кеды Caprice мужские демисезонные, размер 42, цвет черный'', NULL, N''шт.'', N''40-45''),
    (14, N''K345R4'', 3, 2100, 2, 6, 2, 2, N''407700/01-02 Полуботинки мужские CROSBY'', NULL, N''шт.'', N''40-45''),
    (15, N''O754F4'', 2, 5400, 2, 4, 1, 4, N''Туфли женские демисезонные Rieker артикул 55073-68/37'', NULL, N''шт.'', N''36-41''),
    (16, N''G531F4'', 1, 6600, 1, 1, 1, 12, N''Ботинки женские зимние ROMER арт. 893167-01 Черный'', NULL, N''шт.'', N''36-41''),
    (17, N''J542F5'', 6, 500, 1, 1, 2, 13, N''Тапочки мужские Арт.70701-55-67син р.41'', NULL, N''шт.'', N''40-45''),
    (18, N''B431R5'', 1, 2700, 2, 4, 2, 2, N''Мужские кожаные ботинки/мужские ботинки'', NULL, N''шт.'', N''40-45''),
    (19, N''P764G4'', 2, 6800, 1, 6, 1, 15, N''Туфли женские, ARGO, размер 38'', N''11.jpg'', N''шт.'', N''36-41''),
    (20, N''C436G5'', 1, 10200, 1, 5, 1, 15, N''Ботинки женские, ARGO, размер 40'', NULL, N''шт.'', N''36-41''),
    (21, N''F427R5'', 1, 11800, 2, 4, 1, 15, N''Ботинки на молнии с декоративной пряжкой FRAU'', NULL, N''шт.'', N''36-41''),
    (22, N''N457T5'', 3, 4600, 1, 6, 1, 3, N''Полуботинки Ботинки черные зимние, мех'', NULL, N''шт.'', N''36-41''),
    (23, N''D364R4'', 2, 12400, 1, 1, 1, 16, N''Туфли Luiza Belly женские Kate-lazo черные из натуральной замши'', NULL, N''шт.'', N''36-41''),
    (24, N''S326R5'', 6, 9900, 2, 6, 2, 17, N''Мужские кожаные тапочки "Профиль С.Дали"'', NULL, N''шт.'', N''40-45''),
    (25, N''L754R4'', 3, 1700, 1, 1, 1, 2, N''Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный'', NULL, N''шт.'', N''36-41''),
    (26, N''M542T5'', 4, 2800, 2, 4, 2, 18, N''Кроссовки мужские TOFA'', NULL, N''шт.'', N''40-45''),
    (27, N''D268G5'', 2, 4399, 2, 4, 1, 3, N''Туфли Rieker женские демисезонные, размер 36, цвет коричневый'', NULL, N''шт.'', N''36-41''),
    (28, N''T324F5'', 7, 4699, 1, 6, 1, 2, N''Сапоги замша Цвет: синий'', N''12.jpg'', N''шт.'', N''36-41''),
    (29, N''K358H6'', 6, 599, 1, 4, 2, 20, N''Тапочки мужские син р.41'', NULL, N''шт.'', N''40-45''),
    (30, N''H535R5'', 1, 2300, 2, 4, 1, 2, N''Женские Ботинки демисезонные'', NULL, N''шт.'', N''36-41'');
SET IDENTITY_INSERT dbo.[Product] OFF;

INSERT INTO dbo.[ProductStock] ([ProductID], [ShoeSize], [StockQuantity]) VALUES
    (1, 37, 2),
    (1, 38, 4),
    (2, 38, 5),
    (2, 39, 8),
    (3, 42, 2),
    (3, 43, 3),
    (4, 41, 3),
    (4, 42, 5),
    (5, 42, 6),
    (5, 43, 10),
    (6, 41, 2),
    (6, 44, 4),
    (7, 38, 6),
    (7, 39, 8),
    (8, 37, 4),
    (9, 40, 2),
    (9, 41, 4),
    (10, 37, 10),
    (10, 38, 5),
    (11, 41, 3),
    (11, 42, 3),
    (12, 40, 6),
    (12, 41, 8),
    (13, 42, 0),
    (14, 43, 3),
    (15, 37, 9),
    (15, 38, 9),
    (16, 38, 4),
    (16, 39, 5),
    (17, 41, 0),
    (18, 42, 5),
    (19, 38, 10),
    (19, 39, 5),
    (20, 39, 4),
    (20, 40, 5),
    (21, 37, 5),
    (21, 38, 6),
    (22, 38, 6),
    (22, 39, 7),
    (23, 37, 5),
    (24, 42, 7),
    (24, 43, 8),
    (25, 38, 7),
    (26, 42, 3),
    (27, 36, 6),
    (27, 37, 6),
    (28, 38, 5),
    (29, 41, 2),
    (30, 37, 3),
    (30, 38, 4);

SET IDENTITY_INSERT dbo.[Orders] ON;
INSERT INTO dbo.[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES
    (1, ''20250227'', ''20250420'', 1, 4, 901, 1),
    (2, ''20220928'', ''20250421'', 11, 1, 902, 1),
    (3, ''20250321'', ''20250422'', 2, 2, 903, 1),
    (4, ''20250220'', ''20250423'', 11, 3, 904, 1),
    (5, ''20250317'', ''20250424'', 2, 4, 905, 1),
    (6, ''20250301'', ''20250425'', 15, 1, 906, 1),
    (7, ''20250228'', ''20250426'', 3, 2, 907, 1),
    (8, ''20250331'', ''20250427'', 19, 3, 908, 2),
    (9, ''20250402'', ''20250428'', 5, 4, 909, 2),
    (10, ''20250403'', ''20250429'', 19, 4, 910, 2);
SET IDENTITY_INSERT dbo.[Orders] OFF;

INSERT INTO dbo.[OrderItems] ([OrderID], [ProductID], [Quantity]) VALUES
    (1, 1, 2),
    (1, 2, 2),
    (2, 3, 1),
    (2, 4, 1),
    (3, 5, 10),
    (3, 6, 10),
    (4, 7, 5),
    (4, 8, 4),
    (5, 1, 2),
    (5, 2, 2),
    (6, 3, 1),
    (6, 4, 1),
    (7, 5, 10),
    (7, 6, 10),
    (8, 7, 5),
    (8, 8, 4),
    (9, 9, 5),
    (9, 10, 1),
    (10, 11, 5),
    (10, 12, 5);

IF (SELECT COUNT(*) FROM dbo.Product) <> 30
    OR (SELECT COUNT(*) FROM dbo.ProductStock) <> 50
    OR (SELECT SUM(StockQuantity) FROM dbo.ProductStock) <> 252
    OR (SELECT COUNT(*) FROM dbo.Orders) <> 10
    OR (SELECT COUNT(*) FROM dbo.OrderItems) <> 20
    THROW 51001, N''Ошибка проверки импорта.'', 1;
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT (SELECT COUNT(*) FROM dbo.Product) AS [Модели],
       COUNT(*) AS [Варианты], SUM(StockQuantity) AS [Остаток],
       (SELECT COUNT(*) FROM dbo.Users) AS [Пользователи],
       (SELECT COUNT(*) FROM dbo.PickupPoints) AS [Пункты выдачи],
       (SELECT COUNT(*) FROM dbo.Orders) AS [Заказы],
       (SELECT COUNT(*) FROM dbo.OrderItems) AS [Позиции]
FROM dbo.ProductStock;
';
GO
