CREATE TABLE Заявки (
    ID_заявки INT IDENTITY(1,1) PRIMARY KEY,
    ID_партнера INT NOT NULL,
    ID_менеджера INT NOT NULL,
    Дата_pаявки DATETIME DEFAULT GETDATE(),
    Статус NVARCHAR(20) DEFAULT 'Создана',
    Общая_сумма DECIMAL(15,2),
    Сумма_предоплаты DECIMAL(15,2),
    Дата_предоплаты DATETIME,
    Срок_производства DATE,
    Дата_завершения DATETIME,
    FOREIGN KEY (ID_Партнера) REFERENCES Партнеры(ID_Партнера),
    FOREIGN KEY (ID_менеджера) REFERENCES Сотрудники(ID_Сотрудника)
);