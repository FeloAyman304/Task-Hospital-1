using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task_Hospital_1.dataModel
{
    
        [Table("Appoin")]
    [Index(nameof(DoctorId), nameof(AppointmentDate), nameof(AppointmentTime), IsUnique = true)]
    public class Appointment
    {
        public int AppointmentId { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public int? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }

        public bool IsCompleted { get; set; } = false;

    }
}
