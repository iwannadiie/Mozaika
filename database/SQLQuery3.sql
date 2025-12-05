CREATE TABLE Материалы (
    ID_Материала INT IDENTITY(1,1) PRIMARY KEY,
    Тип INT NOT NULL,
    ID_поставщика INT NOT NULL,
    Наименование NVARCHAR(255) NOT NULL,
    Описание NVARCHAR(500),
    Изображение VARBINARY(MAX),
    Количество_в_упаковке DECIMAL(10,2) NOT NULL,
    Единица_измерения NVARCHAR(20) NOT NULL,
    Стоимость DECIMAL(15,2) NOT NULL,
    Текущий_остаток DECIMAL(10,2) DEFAULT 0,
    Минимальный_запас DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (ID_Поставщика) REFERENCES Поставщики(ID_поставщика)
);