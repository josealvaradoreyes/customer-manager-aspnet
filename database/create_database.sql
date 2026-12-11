-- =====================================================================
--  Customer Manager | create_database.sql
--  Motor: SQL Server 2019+ (también LocalDB)
--  Crea la base Clientes2025 con la tabla que usa la aplicación.
-- =====================================================================

IF DB_ID('Clientes2025') IS NULL
    CREATE DATABASE Clientes2025;
GO

USE Clientes2025;
GO

IF OBJECT_ID('dbo.Clientes', 'U') IS NOT NULL
    DROP TABLE dbo.Clientes;
GO

CREATE TABLE dbo.Clientes (
    Cedula     INT            NOT NULL,
    Nombre     NVARCHAR(100)  NOT NULL,
    Apellido1  NVARCHAR(100)  NOT NULL,
    Apellido2  NVARCHAR(100)  NOT NULL,
    CONSTRAINT PK_Clientes PRIMARY KEY (Cedula),
    CONSTRAINT CK_Clientes_Cedula CHECK (Cedula BETWEEN 1 AND 999999999)
);
GO

-- Datos de ejemplo (ficticios)
INSERT INTO dbo.Clientes (Cedula, Nombre, Apellido1, Apellido2) VALUES
(101110111, N'Valeria',  N'Solano',    N'Quesada'),
(202220222, N'Andrés',   N'Mora',      N'Castro'),
(303330333, N'Daniela',  N'Jiménez',   N'Rojas'),
(404440444, N'Mauricio', N'Vargas',    N'Chacón'),
(505550555, N'Sofía',    N'Hernández', N'Araya');
GO
