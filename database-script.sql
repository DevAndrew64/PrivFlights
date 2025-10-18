
-- Script de creación de base de datos - Relacional MS SQL Server
-- Travel Requests API

USE master;
GO

-- Eliminar base de datos si existe
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'TravelRequestsDB')
BEGIN
    ALTER DATABASE TravelRequestsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TravelRequestsDB;
END
GO

-- Crear base de datos
CREATE DATABASE TravelRequestsDB;
GO

USE TravelRequestsDB;
GO


-- Tabla: Users

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Solicitante', 'Aprobador')),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL
);
GO


-- Tabla: TravelRequests

CREATE TABLE TravelRequests (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OriginCity NVARCHAR(100) NOT NULL,
    DestinationCity NVARCHAR(100) NOT NULL,
    DepartureDate DATETIME2 NOT NULL,
    ReturnDate DATETIME2 NOT NULL,
    Justification NVARCHAR(500) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pendiente' CHECK (Status IN ('Pendiente', 'Aprobada', 'Rechazada')),
    UserId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_TravelRequests_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
GO


-- Tabla: PasswordResetCodes

CREATE TABLE PasswordResetCodes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Code NVARCHAR(10) NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    IsUsed BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_PasswordResetCodes_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
GO


-- Índices para mejor rendimiento
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_TravelRequests_UserId ON TravelRequests(UserId);
CREATE INDEX IX_TravelRequests_Status ON TravelRequests(Status);
CREATE INDEX IX_TravelRequests_CreatedAt ON TravelRequests(CreatedAt DESC);
CREATE INDEX IX_PasswordResetCodes_UserId ON PasswordResetCodes(UserId);
CREATE INDEX IX_PasswordResetCodes_Code ON PasswordResetCodes(Code);
GO

-- =============================================
-- Datos de prueba


-- usuarios de prueba
-- Contraseña para todos: "Password123"
INSERT INTO Users (Name, Email, PasswordHash, Role, CreatedAt) VALUES
('Juan Pérez', 'juan.perez@company.com', '$2a$11$xKzKc5vJZ8YXN.qP6qYGheVhV8mP0U5fJhZ9rXZwQyZ5V8mP0U5fJ', 'Solicitante', GETUTCDATE()),
('María García', 'maria.garcia@company.com', '$2a$11$xKzKc5vJZ8YXN.qP6qYGheVhV8mP0U5fJhZ9rXZwQyZ5V8mP0U5fJ', 'Solicitante', GETUTCDATE()),
('Carlos Rodríguez', 'carlos.rodriguez@company.com', '$2a$11$xKzKc5vJZ8YXN.qP6qYGheVhV8mP0U5fJhZ9rXZwQyZ5V8mP0U5fJ', 'Aprobador', GETUTCDATE()),
('Ana Martínez', 'ana.martinez@company.com', '$2a$11$xKzKc5vJZ8YXN.qP6qYGheVhV8mP0U5fJhZ9rXZwQyZ5V8mP0U5fJ', 'Aprobador', GETUTCDATE());
GO

-- Insertar solicitudes de prueba
INSERT INTO TravelRequests (OriginCity, DestinationCity, DepartureDate, ReturnDate, Justification, Status, UserId, CreatedAt) VALUES
('Bogotá', 'Medellín', '2024-02-15', '2024-02-20', 'Reunión con cliente importante para presentación de propuesta comercial', 'Pendiente', 1, GETUTCDATE()),
('Cali', 'Cartagena', '2024-02-10', '2024-02-12', 'Capacitación de equipo de ventas en nuevas herramientas CRM', 'Aprobada', 1, GETUTCDATE()),
('Barranquilla', 'Bucaramanga', '2024-01-20', '2024-01-25', 'Auditoría de procesos en sucursal regional', 'Rechazada', 2, GETUTCDATE()),
('Pereira', 'Manizales', '2024-03-01', '2024-03-03', 'Conferencia anual de liderazgo empresarial', 'Pendiente', 2, GETUTCDATE());
GO

-- Vistas útiles


-- Vista de solicitudes con información del usuario
CREATE VIEW vw_TravelRequestsWithUser AS
SELECT 
    tr.Id,
    tr.OriginCity,
    tr.DestinationCity,
    tr.DepartureDate,
    tr.ReturnDate,
    tr.Justification,
    tr.Status,
    tr.CreatedAt,
    tr.UpdatedAt,
    u.Id AS UserId,
    u.Name AS UserName,
    u.Email AS UserEmail,
    u.Role AS UserRole
FROM TravelRequests tr
INNER JOIN Users u ON tr.UserId = u.Id;
GO

-- Vista de estadísticas por usuario
CREATE VIEW vw_UserStatistics AS
SELECT 
    u.Id,
    u.Name,
    u.Email,
    u.Role,
    COUNT(tr.Id) AS TotalRequests,
    SUM(CASE WHEN tr.Status = 'Pendiente' THEN 1 ELSE 0 END) AS PendingRequests,
    SUM(CASE WHEN tr.Status = 'Aprobada' THEN 1 ELSE 0 END) AS ApprovedRequests,
    SUM(CASE WHEN tr.Status = 'Rechazada' THEN 1 ELSE 0 END) AS RejectedRequests
FROM Users u
LEFT JOIN TravelRequests tr ON u.Id = tr.UserId
GROUP BY u.Id, u.Name, u.Email, u.Role;
GO


-- Procedimientos almacenados útiles

-- SP para obtener solicitudes pendientes
CREATE PROCEDURE sp_GetPendingRequests
AS
BEGIN
    SELECT * FROM vw_TravelRequestsWithUser
    WHERE Status = 'Pendiente'
    ORDER BY CreatedAt DESC;
END
GO

-- SP para obtener estadísticas generales
CREATE PROCEDURE sp_GetGeneralStatistics
AS
BEGIN
    SELECT 
        COUNT(*) AS TotalRequests,
        SUM(CASE WHEN Status = 'Pendiente' THEN 1 ELSE 0 END) AS PendingRequests,
        SUM(CASE WHEN Status = 'Aprobada' THEN 1 ELSE 0 END) AS ApprovedRequests,
        SUM(CASE WHEN Status = 'Rechazada' THEN 1 ELSE 0 END) AS RejectedRequests
    FROM TravelRequests;
END
GO

PRINT 'Base de datos creada exitosamente';
PRINT 'Usuarios de prueba creados con contraseña: Password123';
GO