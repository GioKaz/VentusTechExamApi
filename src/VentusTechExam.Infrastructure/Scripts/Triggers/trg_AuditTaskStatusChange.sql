CREATE OR ALTER TRIGGER trg_AuditTaskStatusChange
ON TaskItems
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(Estatus)
    BEGIN
        INSERT INTO TaskStatusAudit (TaskItemId, OldStatus, NewStatus, ChangedAt, ChangedBy)
        SELECT 
            i.Id,
            d.Estatus,
            i.Estatus,
            GETUTCDATE(),
            i.UsuarioResponsable
        FROM 
            inserted i
        INNER JOIN 
            deleted d ON i.Id = d.Id
        WHERE 
            i.Estatus <> d.Estatus;
    END
END
