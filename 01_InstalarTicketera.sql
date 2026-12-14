USE [master];
GO

IF DB_ID(N'PAP_TICKETSG8') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [PAP_TICKETSG8];');
END;
GO

USE [PAP_TICKETSG8];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- 0 para crear-rol. Cambie a 1 para preparar la base para Front-login.
DECLARE @AplicarAutenticacion BIT = 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.STP_ESTADO', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.STP_ESTADO (
            ESTADO_ID INT IDENTITY(1,1) NOT NULL,
            NOMBRE_ESTADO VARCHAR(100) NOT NULL,
            CONSTRAINT PAP_ESTADO_ID_PK PRIMARY KEY (ESTADO_ID)
        );
    END;

    IF OBJECT_ID(N'dbo.STP_ROL', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.STP_ROL (
            ROL_ID INT IDENTITY(1,1) NOT NULL,
            NOMBRE VARCHAR(100) NOT NULL,
            DESCRIPCION VARCHAR(100) NULL,
            CONSTRAINT PAP_ROL_ID_PK PRIMARY KEY (ROL_ID)
        );
    END;

    IF OBJECT_ID(N'dbo.STP_USUARIO', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.STP_USUARIO (
            USUARIO_ID INT IDENTITY(1,1) NOT NULL,
            NOMBRE VARCHAR(100) NOT NULL,
            PRIMER_APELLIDO VARCHAR(100) NOT NULL,
            SEGUNDO_APELLIDO VARCHAR(100) NOT NULL,
            CORREO VARCHAR(100) NOT NULL,
            ESTADO_ID INT NOT NULL,
            ROL_ID INT NOT NULL,
            ULTIMO_INICIO_SESION DATE NULL,
            CONSTRAINT PAP_USUARIO_ID_PK PRIMARY KEY (USUARIO_ID),
            CONSTRAINT PAP_USUARIO_ESTADO_FK FOREIGN KEY (ESTADO_ID)
                REFERENCES dbo.STP_ESTADO (ESTADO_ID),
            CONSTRAINT PAP_USUARIO_ROL_FK FOREIGN KEY (ROL_ID)
                REFERENCES dbo.STP_ROL (ROL_ID)
        );
    END;

    IF OBJECT_ID(N'dbo.STP_TICKET', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.STP_TICKET (
            TICKET_ID INT IDENTITY(1,1) NOT NULL,
            EVENT_NAME VARCHAR(200) NOT NULL,
            TICKET_TYPE VARCHAR(100) NOT NULL,
            PRICE DECIMAL(12,2) NOT NULL,
            EVENT_DATE DATE NOT NULL,
            REGISTRATION_DATE DATE NOT NULL,
            MODIFICATION_DATE DATE NULL,
            ESTADO_ID INT NOT NULL,
            USUARIO_ID INT NOT NULL,
            CONSTRAINT PAP_TICKET_ID_PK PRIMARY KEY (TICKET_ID),
            CONSTRAINT PAP_TICKET_ESTADO_FK FOREIGN KEY (ESTADO_ID)
                REFERENCES dbo.STP_ESTADO (ESTADO_ID),
            CONSTRAINT PAP_TICKET_USUARIO_FK FOREIGN KEY (USUARIO_ID)
                REFERENCES dbo.STP_USUARIO (USUARIO_ID)
        );
    END;

    IF OBJECT_ID(N'dbo.STP_PANTALLA', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.STP_PANTALLA (
            PANTALLA_ID INT IDENTITY(1,1) PRIMARY KEY,
            CODIGO VARCHAR(40) NOT NULL UNIQUE,
            NOMBRE NVARCHAR(80) NOT NULL
        );
    END;

    IF OBJECT_ID(N'dbo.STP_ROL_PANTALLA', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.STP_ROL_PANTALLA (
            ROL_ID INT NOT NULL,
            PANTALLA_ID INT NOT NULL,
            PRIMARY KEY (ROL_ID, PANTALLA_ID),
            FOREIGN KEY (ROL_ID)
                REFERENCES dbo.STP_ROL (ROL_ID) ON DELETE CASCADE,
            FOREIGN KEY (PANTALLA_ID)
                REFERENCES dbo.STP_PANTALLA (PANTALLA_ID)
        );
    END;

    INSERT INTO dbo.STP_PANTALLA (CODIGO, NOMBRE)
    SELECT nueva.CODIGO, nueva.NOMBRE
    FROM (VALUES
        ('ADMIN_TIQUETES', N'Administrar tiquetes'),
        ('USUARIOS', N'Usuarios'),
        ('ESTADOS', N'Estados'),
        ('ROLES', N'Roles y permisos')
    ) AS nueva (CODIGO, NOMBRE)
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.STP_PANTALLA AS existente
        WHERE existente.CODIGO = nueva.CODIGO
    );

    IF @AplicarAutenticacion = 1
    BEGIN
        IF COL_LENGTH(N'dbo.STP_USUARIO', N'PASSWORD_HASH') IS NULL
        BEGIN
            ALTER TABLE dbo.STP_USUARIO ADD PASSWORD_HASH VARCHAR(200) NULL;
        END;

        IF NOT EXISTS (SELECT 1 FROM dbo.STP_ROL WHERE NOMBRE = 'Administrador')
        BEGIN
            INSERT INTO dbo.STP_ROL (NOMBRE, DESCRIPCION)
            VALUES ('Administrador', 'Acceso a los módulos administrativos');
        END;

        IF NOT EXISTS (SELECT 1 FROM dbo.STP_ROL WHERE NOMBRE = 'Cliente')
        BEGIN
            INSERT INTO dbo.STP_ROL (NOMBRE, DESCRIPCION)
            VALUES ('Cliente', 'Cuenta para usuarios del catálogo de eventos');
        END;

        IF NOT EXISTS (SELECT 1 FROM dbo.STP_ESTADO WHERE NOMBRE_ESTADO = 'Activo')
        BEGIN
            INSERT INTO dbo.STP_ESTADO (NOMBRE_ESTADO) VALUES ('Activo');
        END;

        IF NOT EXISTS (
            SELECT 1
            FROM sys.indexes
            WHERE object_id = OBJECT_ID(N'dbo.STP_USUARIO', N'U')
              AND name = N'UX_STP_USUARIO_CORREO'
        )
        BEGIN
            IF EXISTS (
                SELECT CORREO
                FROM dbo.STP_USUARIO
                GROUP BY CORREO
                HAVING COUNT(*) > 1
            )
            BEGIN
                THROW 50001, N'Hay correos duplicados en STP_USUARIO.', 1;
            END;

            CREATE UNIQUE INDEX UX_STP_USUARIO_CORREO
                ON dbo.STP_USUARIO (CORREO);
        END;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

SELECT PANTALLA_ID, CODIGO, NOMBRE
FROM dbo.STP_PANTALLA
ORDER BY PANTALLA_ID;
GO