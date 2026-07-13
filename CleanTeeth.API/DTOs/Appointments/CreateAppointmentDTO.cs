using System.ComponentModel.DataAnnotations;

namespace CleanTeeth.API.DTOs.Appointments
{
    public class CreateAppointmentDTO
    {
        [Required]
        public required Guid PatientId { get; set; }
        [Required]
        public required Guid DentistId { get; set; }
        [Required]
        public required Guid DentalOfficeId { get; set; }
        [Required]
        public required DateTime Start { get; set; }
        [Required]
        public required DateTime End { get; set; }
    }
}
