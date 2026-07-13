using CleanTeeth.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Contracts.Repositories.Models
{
    public class AppointmentsFilterDTO
    {
        public Guid? PatientId { get; set; }
        public Guid? DentistId { get; set; }
        public Guid? DentalOfficeId { get; set; }
        public AppointmentStatus? appointmentStatus { get; set; }
        public required DateTime StartDate { get; set; }
        public required DateTime EndDate { get; set; }
    }
}
