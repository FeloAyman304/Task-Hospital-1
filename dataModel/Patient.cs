using System.ComponentModel.DataAnnotations.Schema;

namespace Task_Hospital_1.dataModel
{
    [Table("ptint")]
    public class Patient
    {
        public int PatientId { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<Appointment> Appointments { get; set; }


    }
}
