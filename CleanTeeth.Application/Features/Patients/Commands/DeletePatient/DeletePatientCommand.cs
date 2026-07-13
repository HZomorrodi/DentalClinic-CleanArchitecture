using CleanTeeth.Application.Utilities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Commands.DeletePatient
{
    public class DeletePatientCommand : IRequest
    {
        public required Guid Id { get; set; }
    }
}
