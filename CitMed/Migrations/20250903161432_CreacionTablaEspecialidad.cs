using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CitMed.Migrations
{
    /// <inheritdoc />
    public partial class CreacionTablaEspecialidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaActualizacion",
                table: "Empleados");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Empleados",
                newName: "id_empleado");

            migrationBuilder.AlterColumn<int>(
                name: "Estado",
                table: "Empleados",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "EspecialidadId",
                table: "Empleados",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Empleados",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Telefono",
                table: "Empleados",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Especialidad",
                columns: table => new
                {
                    id_especialidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidad", x => x.id_especialidad);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_EspecialidadId",
                table: "Empleados",
                column: "EspecialidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Empleados_Especialidad_EspecialidadId",
                table: "Empleados",
                column: "EspecialidadId",
                principalTable: "Especialidad",
                principalColumn: "id_especialidad",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Empleados_Especialidad_EspecialidadId",
                table: "Empleados");

            migrationBuilder.DropTable(
                name: "Especialidad");

            migrationBuilder.DropIndex(
                name: "IX_Empleados_EspecialidadId",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "EspecialidadId",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Telefono",
                table: "Empleados");

            migrationBuilder.RenameColumn(
                name: "id_empleado",
                table: "Empleados",
                newName: "Id");

            migrationBuilder.AlterColumn<bool>(
                name: "Estado",
                table: "Empleados",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaActualizacion",
                table: "Empleados",
                type: "datetime2",
                nullable: true);
        }
    }
}
