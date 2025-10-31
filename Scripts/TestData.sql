-- =============================================
-- Скрипт для заполнения базы данных 
-- тестовыми данными для танцевальной студии "Meow"
-- 
-- ВЕРСИЯ: Обновлена под актуальную схему БД
-- Исправления:
-- - ScheduleItems: обновлена структура (TrainerId, DayOfWeek, StartTime/EndTime как TIME, IsRecurring, StartDate/EndDate)
-- - Bookings: добавлено ScheduledDate и Notes
-- - Tariffs: DurationDays → ValidityDays
-- - Promotions: DiscountPercent → DiscountPercentage (decimal), добавлен ImageUrl
-- - StudioInfo: Name → StudioName, добавлены Mission, Values, LastUpdated
-- - Reviews: Comment → Text, добавлены AuthorName и ApprovedAt
-- =============================================

USE [DanceStudioDB]
GO

-- ВАЖНО: Переменные в SQL Server существуют только в пределах одного батча (до GO)
-- Поэтому переменные пользователей объявляются в каждом батче, где они используются

-- Очистка существующих данных (опционально)
-- ВНИМАНИЕ: Выполняйте только если нужно пересоздать тестовые данные
/*
DELETE FROM [Bookings]
DELETE FROM [ScheduleItems]
DELETE FROM [DanceStyles]
DELETE FROM [Payments]
DELETE FROM [Attendances]
DELETE FROM [Reviews]
DELETE FROM [Promotions]
DELETE FROM [Tariffs]
DELETE FROM [AspNetUserRoles]
DELETE FROM [AspNetUsers]
GO
*/

-- =============================================
-- 1. Заполнение стилей танцев (DanceStyles)
-- =============================================

SET IDENTITY_INSERT [DanceStyles] ON
GO

INSERT INTO [DanceStyles] ([Id], [Name], [Description], [ImageUrl], [IsActive], [CreatedAt])
VALUES
(1, N'Латиноамериканские танцы', N'Страстные и энергичные танцы включают сальсу, бачату, румбу и ча-ча-ча. Идеально подходят для развития ритма и грации.', N'https://example.com/images/latin.jpg', 1, GETUTCDATE()),
(2, N'Бальные танцы', N'Элегантные классические танцы: вальс, танго, фокстрот. Развивают координацию, осанку и чувство ритма.', N'https://example.com/images/ballroom.jpg', 1, GETUTCDATE()),
(3, N'Hip-Hop', N'Современный уличный стиль с акцентом на свободу движений и индивидуальность. Для всех уровней подготовки.', NULL, 1, GETUTCDATE()),
(4, N'Контемпорари', N'Современный танец, сочетающий элементы классического балета и современных техник. Развивает гибкость и выразительность.', N'https://example.com/images/contemporary.jpg', 1, GETUTCDATE()),
(5, N'Jazz Funk', N'Динамичный стиль с элементами джаза и фанка. Отлично подходит для развития энергии и танцевальной техники.', NULL, 1, GETUTCDATE()),
(6, N'Стрип-пластика', N'Элегантный и женственный стиль, развивающий грацию, гибкость и уверенность в себе.', N'https://example.com/images/strip-plastic.jpg', 1, GETUTCDATE()),
(7, N'Балет', N'Классический балет для всех возрастов. Улучшает осанку, гибкость и координацию движений.', N'https://example.com/images/ballet.jpg', 1, GETUTCDATE()),
(8, N'Восточные танцы', N'Традиционные восточные танцы (Belly Dance) развивают пластику и женственность.', NULL, 1, GETUTCDATE()),
(9, N'Vogue', N'Стиль, зародившийся в нью-йоркской сцене. Развивает актерское мастерство и пластичность.', NULL, 1, GETUTCDATE()),
(10, N'Dancehall', N'Энергичный стиль из Ямайки с акцентом на ритм и свободу движений.', NULL, 1, GETUTCDATE()),
(11, N'Waacking', N'Стиль с акцентом на движения руками и выразительностью. Развивает координацию и актерское мастерство.', NULL, 1, GETUTCDATE()),
(12, N'Кизомба', N'Страстный парный танец из Анголы. Развивает синхронность и чувство партнера.', N'https://example.com/images/kizomba.jpg', 1, GETUTCDATE()),
(13, N'Аргентинское танго', N'Эмоциональный и страстный парный танец. Развивает чувство ритма и партнерства.', N'https://example.com/images/tango.jpg', 1, GETUTCDATE()),
(14, N'Брейк-данс', N'Энергичный уличный стиль с акробатическими элементами. Развивает силу, выносливость и креативность.', NULL, 1, GETUTCDATE()),
(15, N'Afro Dance', N'Танцы африканских культур с акцентом на ритм и свободу движения. Отлично для развития физической формы.', NULL, 1, GETUTCDATE())
GO

SET IDENTITY_INSERT [DanceStyles] OFF
GO

-- =============================================
-- 2. Создание тестовых пользователей
-- =============================================

-- ВАЖНО: Пароли хэшируются через ASP.NET Identity
-- Для тестирования используйте предустановленных пользователей или создайте их через интерфейс регистрации

-- Альтернативно, можно использовать следующий подход для создания пользователей вручную:
/*
-- Пароль будет: Test1234! (нужно заменить на хэш)
-- Используйте ASP.NET Identity для правильного создания пользователей
*/

-- Создание пользователей через ASP.NET Identity (выполняется в приложении)
-- Для тестирования рекомендуется использовать интерфейс регистрации

-- =============================================
-- 3. Получение ID существующих пользователей
-- =============================================
-- Предположим, что пользователи уже созданы через интерфейс регистрации
-- Используем переменные для хранения ID пользователей

-- Если пользователи не созданы, будут использованы фиктивные ID
-- Создайте пользователей через интерфейс регистрации для корректной работы

-- =============================================
-- 4. Заполнение расписания занятий (ScheduleItems)
-- =============================================

-- Переобъявляем переменные в этом батче (они не переносятся через GO)
DECLARE @AdminId NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'admin@dancestudio.meow')
DECLARE @Instructor1Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'instructor1@dancestudio.meow')
DECLARE @Instructor2Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'instructor2@dancestudio.meow')
DECLARE @Instructor3Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'instructor3@dancestudio.meow')
DECLARE @Student1Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'student1@test.com')
DECLARE @Student2Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'student2@test.com')

-- Расчет дат для занятий
DECLARE @Today DATE = CAST(GETDATE() AS DATE)
DECLARE @NextMonth DATE = DATEADD(MONTH, 1, @Today)

-- DayOfWeek: 0=Воскресенье, 1=Понедельник, 2=Вторник, 3=Среда, 4=Четверг, 5=Пятница, 6=Суббота
-- Для одноразовых занятий вычисляем день недели
DECLARE @FutureDate1 DATE = DATEADD(DAY, 7, @Today)
DECLARE @FutureDate2 DATE = DATEADD(DAY, 8, @Today)
-- В SQL Server DATEPART(WEEKDAY, date): 1=Воскресенье, 2=Понедельник и т.д.
-- Для конвертации в .NET формат (0=Воскресенье): (DATEPART(WEEKDAY, date) + 5) % 7
DECLARE @DayOfWeek1 INT = (DATEPART(WEEKDAY, @FutureDate1) + 5) % 7
DECLARE @DayOfWeek2 INT = (DATEPART(WEEKDAY, @FutureDate2) + 5) % 7

SET IDENTITY_INSERT [ScheduleItems] ON

INSERT INTO [ScheduleItems] ([Id], [DanceStyleId], [TrainerId], [DayOfWeek], [StartTime], [EndTime], [MaxParticipants], [Description], [IsRecurring], [StartDate], [EndDate], [IsActive])
VALUES
-- Понедельник (DayOfWeek = 1)
(1, 1, ISNULL(@Instructor1Id, N'00000000-0000-0000-0000-000000000001'), 1, 
 CAST('10:00:00' AS TIME), CAST('11:30:00' AS TIME), 
 12, N'Групповое занятие для начинающих', 
 1, @Today, @NextMonth, 1),

(2, 3, ISNULL(@Instructor2Id, N'00000000-0000-0000-0000-000000000002'), 1,
 CAST('14:00:00' AS TIME), CAST('15:30:00' AS TIME),
 15, N'Hip-Hop для среднего уровня',
 1, @Today, @NextMonth, 1),

(3, 4, ISNULL(@Instructor3Id, N'00000000-0000-0000-0000-000000000003'), 1,
 CAST('18:00:00' AS TIME), CAST('19:30:00' AS TIME),
 10, N'Контемпорари - продвинутый уровень',
 1, @Today, @NextMonth, 1),

-- Вторник (DayOfWeek = 2)
(4, 2, ISNULL(@Instructor1Id, N'00000000-0000-0000-0000-000000000001'), 2,
 CAST('10:30:00' AS TIME), CAST('12:00:00' AS TIME),
 8, N'Бальные танцы - классический вальс',
 1, @Today, @NextMonth, 1),

(5, 5, ISNULL(@Instructor2Id, N'00000000-0000-0000-0000-000000000002'), 2,
 CAST('16:00:00' AS TIME), CAST('17:30:00' AS TIME),
 12, N'Jazz Funk - динамичные движения',
 1, @Today, @NextMonth, 1),

-- Среда (DayOfWeek = 3)
(6, 6, ISNULL(@Instructor3Id, N'00000000-0000-0000-0000-000000000003'), 3,
 CAST('11:00:00' AS TIME), CAST('12:30:00' AS TIME),
 10, N'Стрип-пластика для начинающих',
 1, @Today, @NextMonth, 1),

(7, 7, ISNULL(@Instructor1Id, N'00000000-0000-0000-0000-000000000001'), 3,
 CAST('15:00:00' AS TIME), CAST('16:30:00' AS TIME),
 8, N'Балет - основы классической техники',
 1, @Today, @NextMonth, 1),

-- Четверг (DayOfWeek = 4)
(8, 12, ISNULL(@Instructor2Id, N'00000000-0000-0000-0000-000000000002'), 4,
 CAST('19:00:00' AS TIME), CAST('20:30:00' AS TIME),
 12, N'Кизомба - парный танец',
 1, @Today, @NextMonth, 1),

-- Пятница (DayOfWeek = 5)
(9, 13, ISNULL(@Instructor3Id, N'00000000-0000-0000-0000-000000000003'), 5,
 CAST('18:30:00' AS TIME), CAST('20:00:00' AS TIME),
 10, N'Аргентинское танго - страсть и элегантность',
 1, @Today, @NextMonth, 1),

-- Суббота (DayOfWeek = 6)
(10, 1, ISNULL(@Instructor1Id, N'00000000-0000-0000-0000-000000000001'), 6,
 CAST('12:00:00' AS TIME), CAST('13:30:00' AS TIME),
 15, N'Латино для начинающих - открытый урок',
 1, @Today, @NextMonth, 1),

(11, 3, ISNULL(@Instructor2Id, N'00000000-0000-0000-0000-000000000002'), 6,
 CAST('15:00:00' AS TIME), CAST('16:30:00' AS TIME),
 12, N'Hip-Hop интенсив',
 1, @Today, @NextMonth, 1),

-- Воскресенье (DayOfWeek = 0)
(12, 4, ISNULL(@Instructor3Id, N'00000000-0000-0000-0000-000000000003'), 0,
 CAST('11:00:00' AS TIME), CAST('12:30:00' AS TIME),
 10, N'Контемпорари - выходной интенсив',
 1, @Today, @NextMonth, 1),

-- Одноразовые занятия (IsRecurring = 0)
(13, 1, ISNULL(@Instructor1Id, N'00000000-0000-0000-0000-000000000001'), 
 @DayOfWeek1,
 CAST('10:00:00' AS TIME), CAST('11:30:00' AS TIME),
 12, N'Латино - специальное занятие',
 0, @FutureDate1, NULL, 1),

(14, 2, ISNULL(@Instructor2Id, N'00000000-0000-0000-0000-000000000002'),
 @DayOfWeek2,
 CAST('14:00:00' AS TIME), CAST('15:30:00' AS TIME),
 8, N'Бальные танцы - мастер-класс',
 0, @FutureDate2, NULL, 1),

-- Еще одно рекуррентное занятие
(15, 8, ISNULL(@Instructor3Id, N'00000000-0000-0000-0000-000000000003'), 4,
 CAST('13:00:00' AS TIME), CAST('14:30:00' AS TIME),
 10, N'Восточные танцы - регулярное занятие',
 1, @Today, @NextMonth, 1)

GO

SET IDENTITY_INSERT [ScheduleItems] OFF
GO

-- =============================================
-- 5. Заполнение бронирований (Bookings)
-- =============================================

SET IDENTITY_INSERT [Bookings] ON
GO

-- Переобъявляем переменные в этом батче
DECLARE @Student1Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'student1@test.com')
DECLARE @Student2Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'student2@test.com')
DECLARE @Today DATE = CAST(GETDATE() AS DATE)

IF @Student1Id IS NOT NULL AND @Student2Id IS NOT NULL
BEGIN
    INSERT INTO [Bookings] ([Id], [UserId], [ScheduleItemId], [BookingDate], [ScheduledDate], [Status], [Notes])
    VALUES
    (1, @Student1Id, 1, @Today, @Today, N'Активна', NULL),
    (2, @Student1Id, 3, @Today, @Today, N'Активна', NULL),
    (3, @Student2Id, 2, @Today, @Today, N'Активна', NULL),
    (4, @Student2Id, 6, DATEADD(DAY, 2, @Today), DATEADD(DAY, 2, @Today), N'Активна', NULL),
    (5, @Student1Id, 8, DATEADD(DAY, 3, @Today), DATEADD(DAY, 3, @Today), N'Активна', N'Предварительная запись')
END
ELSE
BEGIN
    PRINT N'Пользователи-студенты не найдены. Бронирования не созданы.'
END

GO

SET IDENTITY_INSERT [Bookings] OFF
GO

-- =============================================
-- 6. Заполнение тарифов (Tariffs)
-- =============================================

SET IDENTITY_INSERT [Tariffs] ON
GO

INSERT INTO [Tariffs] ([Id], [Name], [Description], [Price], [NumberOfClasses], [ValidityDays], [IsActive], [CreatedAt])
VALUES
(1, N'Разовое занятие', N'Одно занятие на ваш выбор', 1500.00, 1, 1, 1, GETUTCDATE()),
(2, N'Абонемент на месяц (8 занятий)', N'8 занятий в течение месяца', 10000.00, 8, 30, 1, GETUTCDATE()),
(3, N'Абонемент на месяц (12 занятий)', N'12 занятий в течение месяца', 14000.00, 12, 30, 1, GETUTCDATE()),
(4, N'Абонемент на 3 месяца', N'Неограниченное количество занятий на 3 месяца', 35000.00, 999, 90, 1, GETUTCDATE()),
(5, N'Пробное занятие', N'Первое занятие со скидкой', 800.00, 1, 1, 1, GETUTCDATE())

GO

SET IDENTITY_INSERT [Tariffs] OFF
GO

-- =============================================
-- 7. Заполнение акций (Promotions)
-- =============================================

SET IDENTITY_INSERT [Promotions] ON
GO

INSERT INTO [Promotions] ([Id], [Title], [Description], [DiscountPercentage], [StartDate], [EndDate], [IsActive], [ImageUrl], [CreatedAt])
VALUES
(1, N'Новогодняя скидка 20%', N'Скидка 20% на все абонементы до конца января', 20.00, 
 DATETIMEFROMPARTS(YEAR(GETDATE()), 12, 20, 0, 0, 0, 0),
 DATETIMEFROMPARTS(YEAR(GETDATE()) + 1, 1, 31, 23, 59, 59, 0), 1, NULL, GETUTCDATE()),
 
(2, N'Приведи друга - получи скидку', N'Приводи друга и получай 15% скидку на следующий месяц', 15.00,
 CAST(GETDATE() AS DATE),
 DATETIMEFROMPARTS(YEAR(GETDATE()) + 1, 12, 31, 23, 59, 59, 0), 1, NULL, GETUTCDATE()),
 
(3, N'Скидка на утренние занятия', N'20% скидка на все занятия, начинающиеся до 12:00', 20.00,
 CAST(GETDATE() AS DATE),
 DATETIMEFROMPARTS(YEAR(GETDATE()) + 1, 12, 31, 23, 59, 59, 0), 1, NULL, GETUTCDATE()),
 
(4, N'Студенческая скидка', N'Скидка 25% для студентов при предъявлении студенческого билета', 25.00,
 CAST(GETDATE() AS DATE),
 DATETIMEFROMPARTS(YEAR(GETDATE()) + 1, 12, 31, 23, 59, 59, 0), 1, NULL, GETUTCDATE())

GO

SET IDENTITY_INSERT [Promotions] OFF
GO

-- =============================================
-- 8. Заполнение информации о студии (StudioInfo)
-- =============================================

SET IDENTITY_INSERT [StudioInfo] ON
GO

INSERT INTO [StudioInfo] ([Id], [StudioName], [Address], [Phone], [Email], [Description], [Mission], [Values], [WorkingHours], [ImageUrl], [LastUpdated])
VALUES
(1, N'Танцевальная студия "Meow"',
 N'Москва, ул. Танцевальная, д. 1, метро "Танцевальная"',
 N'+7 (999) 123-45-67',
 N'info@dancestudiomeow.ru',
 N'Современная танцевальная студия в центре города. Мы предлагаем широкий спектр направлений от классики до современных стилей. Профессиональные инструкторы, комфортные залы и дружелюбная атмосфера.',
 N'Мы стремимся создать дружелюбную и поддерживающую атмосферу, где каждый ученик может развивать свои танцевальные навыки, независимо от возраста или уровня подготовки. Наша цель - вдохновить людей на творчество и помочь им обрести уверенность в себе через танец.',
 N'Качество обучения - Профессиональные инструкторы и современные методики; Поддержка - Индивидуальный подход к каждому ученику; Творчество - Поощрение самовыражения и креативности; Сообщество - Создание дружелюбной танцевальной семьи',
 N'Пн-Пт: 9:00 - 22:00, Сб-Вс: 10:00 - 20:00',
 NULL, GETUTCDATE())

GO

SET IDENTITY_INSERT [StudioInfo] OFF
GO

-- =============================================
-- 9. Заполнение отзывов (Reviews)
-- =============================================

SET IDENTITY_INSERT [Reviews] ON
GO

-- Переобъявляем переменные в этом батче
DECLARE @Student1Id NVARCHAR(450) = (SELECT TOP 1 Id FROM [AspNetUsers] WHERE Email = 'student1@test.com')

IF @Student1Id IS NOT NULL
BEGIN
    DECLARE @User1Name NVARCHAR(255) = (SELECT FirstName + ' ' + LastName FROM [AspNetUsers] WHERE Id = @Student1Id)
    
    INSERT INTO [Reviews] ([Id], [UserId], [Rating], [Text], [AuthorName], [IsApproved], [CreatedAt], [ApprovedAt])
    VALUES
    (1, @Student1Id, 5, N'Отличное занятие! Преподаватель все объясняет очень понятно. Атмосфера дружелюбная, рекомендую!', 
     ISNULL(@User1Name, N'Иван П.'), 1, DATEADD(DAY, -5, GETUTCDATE()), DATEADD(DAY, -5, GETUTCDATE())),
    (2, @Student1Id, 4, N'Хорошее занятие, но хотелось бы больше практики. В целом довольна.', 
     ISNULL(@User1Name, N'Иван П.'), 1, DATEADD(DAY, -2, GETUTCDATE()), DATEADD(DAY, -2, GETUTCDATE()))
END
ELSE
BEGIN
    -- Создаем отзывы даже без пользователей, для демонстрации структуры
    INSERT INTO [Reviews] ([Id], [UserId], [Rating], [Text], [AuthorName], [IsApproved], [CreatedAt], [ApprovedAt])
    VALUES
    (1, N'00000000-0000-0000-0000-000000000001', 5, N'Отличное занятие! Преподаватель все объясняет очень понятно. Атмосфера дружелюбная, рекомендую!', 
     N'Иван П.', 1, DATEADD(DAY, -5, GETUTCDATE()), DATEADD(DAY, -5, GETUTCDATE())),
    (2, N'00000000-0000-0000-0000-000000000001', 4, N'Хорошее занятие, но хотелось бы больше практики. В целом довольна.', 
     N'Мария И.', 1, DATEADD(DAY, -2, GETUTCDATE()), DATEADD(DAY, -2, GETUTCDATE()))
END

GO

SET IDENTITY_INSERT [Reviews] OFF
GO

-- =============================================
-- Проверка созданных данных
-- =============================================

PRINT N'========================================'
PRINT N'Тестовые данные успешно созданы!'
PRINT N'========================================'
PRINT N'Стилей танцев: ' + CAST((SELECT COUNT(*) FROM [DanceStyles]) AS NVARCHAR)
PRINT N'Занятий в расписании: ' + CAST((SELECT COUNT(*) FROM [ScheduleItems]) AS NVARCHAR)
PRINT N'Тарифов: ' + CAST((SELECT COUNT(*) FROM [Tariffs]) AS NVARCHAR)
PRINT N'Акций: ' + CAST((SELECT COUNT(*) FROM [Promotions]) AS NVARCHAR)
PRINT N'========================================'

GO



