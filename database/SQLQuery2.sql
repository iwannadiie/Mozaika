CREATE TABLE Сотрудники (
    ID_Сотрудника INT IDENTITY(1,1) PRIMARY KEY,
	Логин NVARCHAR(60),
	Пароль NVARCHAR(255),
	Роль NVARCHAR(40),
	ФИО NVARCHAR(MAX),
	Дата_рождения DATE,
	Паспорт NVARCHAR(20),
	Банковские_реквизиты NVARCHAR(255),
	Семейное_положение NVARCHAR(50),
	Состояние_здоровья NVARCHAR(100)
);
