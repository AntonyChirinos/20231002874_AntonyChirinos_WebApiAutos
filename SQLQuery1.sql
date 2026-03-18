CREATE DATABASE AutosDB;
GO

USE AutosDB;
GO

IF OBJECT_ID('Autos', 'U') IS NOT NULL DROP TABLE Autos;

IF OBJECT_ID('Categorias', 'U') IS NOT NULL DROP TABLE Categorias;
GO

CREATE TABLE Categorias (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Activo BIT DEFAULT 1
);
GO

CREATE TABLE Autos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500),
    Precio DECIMAL(18,2) NOT NULL,
    Activo BIT DEFAULT 1,
    
    CategoriaId INT NOT NULL,
    CONSTRAINT FK_Autos_Categorias FOREIGN KEY (CategoriaId) 
    REFERENCES Categorias(Id) ON DELETE CASCADE
);
GO

INSERT INTO Categorias (Nombre, Activo) VALUES ('Turismo', 1), ('Pick-up', 1), ('SUV', 1);

INSERT INTO Autos (Nombre, Descripcion, Precio, CategoriaId, Activo)
VALUES 
('Honda Civic', 'Sedán color Gris', 22000.00, 1, 1),
('Toyota Hilux', '4x4 Doble Cabina', 42000.00, 2, 1),
('Hyundai Tucson', 'Camioneta Familiar', 28000.00, 3, 1);
GO

SELECT * FROM Categorias;
SELECT * FROM Autos;