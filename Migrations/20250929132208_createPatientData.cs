using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_Hospital_1.Migrations
{
    /// <inheritdoc />
    public partial class createPatientData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("create table ptint (\tPatientId INT,\tName VARCHAR(50));insert into ptint (PatientId, Name) values (1, 'Cathyleen');insert into ptint (PatientId, Name) values (2, 'Sal');insert into ptint (PatientId, Name) values (3, 'Jameson');insert into ptint (PatientId, Name) values (4, 'Jaquenetta');insert into ptint (PatientId, Name) values (5, 'Esdras');insert into ptint (PatientId, Name) values (6, 'Neall');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE ptint;");
        }
    }
}
