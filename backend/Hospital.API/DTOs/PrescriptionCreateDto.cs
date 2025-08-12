namespace Hospital.API.DTOs
{
    public class PrescriptionCreateDto
    {
        public int AppointmentId { get; set; }
        public string Medication { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
    }
}
