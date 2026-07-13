using CleanTeeth.Application.Utilities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientDetail
{
    public class PatientDetailQuery : IRequest<PatientDetailDTO>
    {
        public required Guid Id { get; set; }
    }
}
