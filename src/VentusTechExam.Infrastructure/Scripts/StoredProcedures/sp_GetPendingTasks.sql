CREATE OR ALTER PROCEDURE sp_GetPendingTasks
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        UsuarioResponsable AS Usuario,
        SUM(CASE WHEN Estatus = 0 THEN 1 ELSE 0 END) AS TotalPendientes,
        SUM(CASE WHEN Estatus IN (0, 1) AND FechaLimite < GETUTCDATE() THEN 1 ELSE 0 END) AS TotalVencidas
    FROM 
        TaskItems
    GROUP BY 
        UsuarioResponsable;
END
