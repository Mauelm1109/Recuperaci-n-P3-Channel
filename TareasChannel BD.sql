CREATE DATABASE TareasChannel;
GO

USE TareasChannel;
GO

-- Tabla de Usuarios
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL
);

-- Tabla de Tareas
CREATE TABLE Tareas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Descripcion NVARCHAR(200) NOT NULL,
    Estado NVARCHAR(20) NOT NULL, -- Pendiente, EnProceso, Finalizada
    FechaLimite DATE NOT NULL,
    UsuarioId INT NOT NULL,
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);