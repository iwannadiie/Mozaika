CREATE TABLE Склад (
    ID_Записи INT PRIMARY KEY IDENTITY(1,1),
    Тип NVARCHAR(50) NOT NULL,
    ID_Материала INT NOT NULL, 
    Наименование NVARCHAR(255) NOT NULL,
    Единица_измерения NVARCHAR(50) NOT NULL,
    Количество DECIMAL(10,2) NOT NULL,
    Дата_обновления DATE,
    Цена DECIMAL(10,2) NULL,
    Описание NVARCHAR(MAX) NULL,
    FOREIGN KEY (ID_Материала) REFERENCES Материалы(ID_Материала)
);