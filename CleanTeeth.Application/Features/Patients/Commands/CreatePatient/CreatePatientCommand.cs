using CleanTeeth.Application.Utilities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Commands.CreatePatient
{
    public class CreatePatientCommand : IRequest<Guid>
    {
        public required string Name { get; set; }
        public required string Email { get; set; }

    }
}
