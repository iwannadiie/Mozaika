CREATE TABLE Поставщики (
    ID_Поставщика INT IDENTITY(1,1) PRIMARY KEY,
    Тип NVARCHAR(50),
    Наименование NVARCHAR(255) NOT NULL,
    ИНН NVARCHAR(12) NOT NULL UNIQUE,
	История_поставок NVARCHAR(255) NOT NULL,
    Рейтинг DECIMAL(3,2) DEFAULT 5.0
);