-- Ejecutar sobre una base PAP_TICKETSG8 que ya tenga las tablas del proyecto.
USE PAP_TICKETSG8;
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.STP_USUARIO', N'PASSWORD_HASH') IS NULL
    BEGIN
        ALTER TABLE dbo.STP_USUARIO
            ADD PASSWORD_HASH VARCHAR(200) NULL;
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
        INSERT INTO dbo.STP_ESTADO (NOMBRE_ESTADO)
        VALUES ('Activo');
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.STP_USUARIO')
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
            THROW 50001, 'Hay correos duplicados en STP_USUARIO. Revisalos antes de crear el índice único.', 1;
        END;

        CREATE UNIQUE INDEX UX_STP_USUARIO_CORREO
            ON dbo.STP_USUARIO (CORREO);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;