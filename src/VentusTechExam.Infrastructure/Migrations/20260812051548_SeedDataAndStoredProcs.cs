using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VentusTechExam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataAndStoredProcs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var spSql = @"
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
END";
            migrationBuilder.Sql(spSql);

            var triggerSql = @"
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
END";
            migrationBuilder.Sql(triggerSql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetPendingTasks;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_AuditTaskStatusChange;");
        }
    }
}
