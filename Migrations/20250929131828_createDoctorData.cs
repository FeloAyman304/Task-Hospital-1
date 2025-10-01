using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_Hospital_1.Migrations
{
    /// <inheritdoc />
    public partial class createDoctorData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("create table dr (\tDoctorId INT,\tImg VARCHAR(11),\tName VARCHAR(10),\tSpecialization VARCHAR(10));insert into dr (DoctorId, Img, Name, Specialization) values (1, 'doctor2.jbg', 'Dr.youssef', 'Pediatrics');insert into dr (DoctorId, Img, Name, Specialization) values (2, 'doctor5.jbg', 'Dr.Mohamed', 'Cardiology');insert into dr (DoctorId, Img, Name, Specialization) values (3, 'doctor2.jbg', 'Dr.Felo', 'Cardiology');insert into dr (DoctorId, Img, Name, Specialization) values (4, 'doctor6.jbg', 'Dr.Ahmed', 'Neurology');insert into dr (DoctorId, Img, Name, Specialization) values (5, 'doctor3.jbg', 'Dr.Fady', 'Pediatrics');insert into dr (DoctorId, Img, Name, Specialization) values (6, 'doctor2.jbg', 'Dr.Felo', 'Cardiology');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE dr;");
        }
    }
}
