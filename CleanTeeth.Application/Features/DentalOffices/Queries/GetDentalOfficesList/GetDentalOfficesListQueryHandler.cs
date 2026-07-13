using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficesList
{
    public class GetDentalOfficesListQueryHandler(IDentalOfficeRepository repository) : IRequestHandler<GetDentalOfficesListQuery, List<DentalOfficesListDTO>>
    {
        private readonly IDentalOfficeRepository repository = repository;

        public async Task<List<DentalOfficesListDTO>> Handle(GetDentalOfficesListQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<DentalOffice> re = await repository.GetAll();
            return re.Select(d => new DentalOfficesListDTO
            {
                Id = d.Id,
                Name = d.Name,
            }).ToList();
        }
    }
}
