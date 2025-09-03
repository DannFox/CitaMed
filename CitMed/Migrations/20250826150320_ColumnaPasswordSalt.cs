using Microsoft.EntityFrameworkCore.Migrations;
using System.Security.Policy;

#nullable disable

namespace CitMed.Migrations
{
    /// <inheritdoc />
    public partial class ColumnaPasswordSalt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordSalt",
                table: "Credenciales",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            var (hash, salt) = CitMed.Helpers.PasswordHelper.HashPassword("MiPassword123");

            migrationBuilder.Sql($@"
        INSERT INTO Empleados (Nombres, Apellidos, Genero, FechaNacimiento, DUI, NIT, Correo, Direccion, Estado, FechaCreacion)
        VALUES (
            'Administrador', 'General', 'M', '1980-01-01', '00000000-0', '0000-000000-000-0', 'admin@citmed.local', 'Oficina Central', 1, GETDATE()
        );

        DECLARE @IdEmpleado INT = (SELECT TOP 1 Id FROM Empleados WHERE Correo = 'admin@citmed.local');

        INSERT INTO Credenciales (IdEmpleado, PasswordHash, PasswordSalt, FechaUltimoCambio, IntentosFallidos, BloqueadoHasta, RequiereCambioPassword)
        VALUES (
            @IdEmpleado,
            '{hash}',
            '{salt}',
            GETDATE(),
            0,
            NULL,
            0
        );
    ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordSalt",
                table: "Credenciales");
        }
    }
}
