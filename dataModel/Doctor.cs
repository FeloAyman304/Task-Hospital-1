using System.ComponentModel.DataAnnotations.Schema;

namespace Task_Hospital_1.dataModel
{

    [Table("dr")]
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string Img { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; }
        public List<Appointment> Appointments { get; set; }

    }
}
