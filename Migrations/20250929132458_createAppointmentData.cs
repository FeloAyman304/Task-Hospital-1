using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_Hospital_1.Migrations
{
    /// <inheritdoc />
    public partial class createAppointmentData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("create table Appoin (\tAppointmentId INT,\tDoctorId INT,\tPatientId INT,\tAppointmentDate DATE,\tAppointmentTime VARCHAR(50),\tIsCompleted INT);insert into Appoin (AppointmentId, DoctorId, PatientId, AppointmentDate, AppointmentTime, IsCompleted) values (173, 212, 297, '10/15/2025', '8:57 AM', 1);insert into Appoin (AppointmentId, DoctorId, PatientId, AppointmentDate, AppointmentTime, IsCompleted) values (214, 909, 287, '10/6/2025', '4:58 PM', 0);insert into Appoin (AppointmentId, DoctorId, PatientId, AppointmentDate, AppointmentTime, IsCompleted) values (940, 440, 325, '10/27/2025', '1:17 PM', 0);insert into Appoin (AppointmentId, DoctorId, PatientId, AppointmentDate, AppointmentTime, IsCompleted) values (822, 424, 789, '10/3/2025', '8:16 AM', 1);insert into Appoin (AppointmentId, DoctorId, PatientId, AppointmentDate, AppointmentTime, IsCompleted) values (571, 886, 199, '10/14/2025', '3:11 PM', 1);insert into Appoin (AppointmentId, DoctorId, PatientId, AppointmentDate, AppointmentTime, IsCompleted) values (220, 166, 497, '10/14/2025', '9:47 AM', 0);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Appoin;");
        }
    }
}
