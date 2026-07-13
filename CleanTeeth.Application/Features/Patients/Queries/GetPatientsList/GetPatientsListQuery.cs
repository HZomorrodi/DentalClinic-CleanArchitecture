using CleanTeeth.Application.Utilities;
using CleanTeeth.Application.Utilities.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientsList
{
    public class GetPatientsListQuery : PatientsFilterDTO, IRequest<PaginatedDTO<GetPatientsListDTO>>
    {

    }
}
