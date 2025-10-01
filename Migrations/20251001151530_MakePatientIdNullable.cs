using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_Hospital_1.Migrations
{
    /// <inheritdoc />
    public partial class MakePatientIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Doctors_DoctorId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Patients_PatientId",
                table: "Appointments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Patients",
                table: "Patients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Doctors",
                table: "Doctors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Appointments",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_DoctorId",
                table: "Appointments");

            migrationBuilder.RenameTable(
                name: "Patients",
                newName: "ptint");

            migrationBuilder.RenameTable(
                name: "Doctors",
                newName: "dr");

            migrationBuilder.RenameTable(
                name: "Appointments",
                newName: "Appoin");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_PatientId",
                table: "Appoin",
                newName: "IX_Appoin_PatientId");

            migrationBuilder.AlterColumn<int>(
                name: "PatientId",
                table: "Appoin",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ptint",
                table: "ptint",
                column: "PatientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_dr",
                table: "dr",
                column: "DoctorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Appoin",
                table: "Appoin",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Appoin_DoctorId_AppointmentDate_AppointmentTime",
                table: "Appoin",
                columns: new[] { "DoctorId", "AppointmentDate", "AppointmentTime" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Appoin_dr_DoctorId",
                table: "Appoin",
                column: "DoctorId",
                principalTable: "dr",
                principalColumn: "DoctorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appoin_ptint_PatientId",
                table: "Appoin",
                column: "PatientId",
                principalTable: "ptint",
                principalColumn: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appoin_dr_DoctorId",
                table: "Appoin");

            migrationBuilder.DropForeignKey(
                name: "FK_Appoin_ptint_PatientId",
                table: "Appoin");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ptint",
                table: "ptint");

            migrationBuilder.DropPrimaryKey(
                name: "PK_dr",
                table: "dr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Appoin",
                table: "Appoin");

            migrationBuilder.DropIndex(
                name: "IX_Appoin_DoctorId_AppointmentDate_AppointmentTime",
                table: "Appoin");

            migrationBuilder.RenameTable(
                name: "ptint",
                newName: "Patients");

            migrationBuilder.RenameTable(
                name: "dr",
                newName: "Doctors");

            migrationBuilder.RenameTable(
                name: "Appoin",
                newName: "Appointments");

            migrationBuilder.RenameIndex(
                name: "IX_Appoin_PatientId",
                table: "Appointments",
                newName: "IX_Appointments_PatientId");

            migrationBuilder.AlterColumn<int>(
                name: "PatientId",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Patients",
                table: "Patients",
                column: "PatientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Doctors",
                table: "Doctors",
                column: "DoctorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Appointments",
                table: "Appointments",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId",
                table: "Appointments",
                column: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Doctors_DoctorId",
                table: "Appointments",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "DoctorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Patients_PatientId",
                table: "Appointments",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
