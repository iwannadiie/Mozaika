CREATE TABLE Партнеры (
    ID_Партнера INT IDENTITY(1,1) PRIMARY KEY,
	Тип NVARCHAR(150) NOT NULL,
    Наименование_Компании NVARCHAR(300) NOT NULL,
    Юр_адрес NVARCHAR(500) NOT NULL,
    ИНН NVARCHAR(20) NOT NULL UNIQUE,
    ФИО_директора NVARCHAR(300) NOT NULL,
    Телефон NVARCHAR(25),
    Почта NVARCHAR(150),
    Логотип NVARCHAR(300),
    Рейтинг DECIMAL(3,2) DEFAULT 5.0,
	Места_продаж NVARCHAR (MAX),
	История_реализации_продукта NVARCHAR(MAX)
);