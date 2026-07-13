using CleanTeeth.Application.Utilities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice
{
    public class CreateDentalOfficeCommand : IRequest<Guid>
    {
        public required string Name { get; set; }
    }
}
