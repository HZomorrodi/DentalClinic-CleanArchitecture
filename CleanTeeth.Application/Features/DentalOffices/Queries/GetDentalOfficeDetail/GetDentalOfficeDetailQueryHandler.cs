using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail
{
    public class GetDentalOfficeDetailQueryHandler(IDentalOfficeRepository repository) : IRequestHandler<GetDentalOfficeDetailQuery, GetDentalOfficeDetailDTO>
    {
        private readonly IDentalOfficeRepository repository = repository;

        public async Task<GetDentalOfficeDetailDTO> Handle(GetDentalOfficeDetailQuery request, CancellationToken cancellationToken)
        {
            DentalOffice? dentalOffice = await repository.GetById(request.Id) ?? throw new NotFoundException();
            return dentalOffice.ToDTO();
        }
    }
}
