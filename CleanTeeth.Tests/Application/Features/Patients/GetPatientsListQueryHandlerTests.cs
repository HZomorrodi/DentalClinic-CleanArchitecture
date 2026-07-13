using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientsList;
using CleanTeeth.Application.Utilities.Common;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Application.Features.Patients
{
    [TestClass]
    public class GetPatientsListQueryHandlerTests
    {
        private IPatientRepository repository;
        private GetPatientsListQueryHandler getPatientsListQueryHandler;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IPatientRepository>();
            getPatientsListQueryHandler = new GetPatientsListQueryHandler(repository);
        }
        [TestMethod]
        public async Task Handle_ValidQuery_ReturnsPatientsPaginated()
        {
            int page = 1;
            int pageSize = 10;
            GetPatientsListQuery query = new()
            {
                Page = page,
                RecordsPerPage = pageSize,
            };
            List<Patient> patients =
                [
                new Patient("Name1", new Email("Name1@gmail.com")),
                new Patient("Name2", new Email("Name2@gmail.com")),
                ];

            repository.GetFiltered(Arg.Any<PatientsFilterDTO>()).Returns(patients);
            repository.GetTotalAmountOfRecords().Returns(10);

            PaginatedDTO<GetPatientsListDTO> result = await getPatientsListQueryHandler.Handle(query, CancellationToken.None);

            Assert.AreEqual(10, result.TotalAmountOfRecords);
            Assert.AreEqual(2, result.Elements.Count);
        }
        [TestMethod]
        public async Task Handle_WhenThereAreNoPatients_ReturnsEmptyListAndZero()
        {
            int page = 1;
            int pageSize = 10;
            GetPatientsListQuery query = new()
            {
                Page = page,
                RecordsPerPage = pageSize,
            };
             

            repository.GetFiltered(Arg.Any<PatientsFilterDTO>()).Returns([]);
            repository.GetTotalAmountOfRecords().Returns(0);

            PaginatedDTO<GetPatientsListDTO> result = await getPatientsListQueryHandler.Handle(query, CancellationToken.None);

            Assert.AreEqual(0, result.TotalAmountOfRecords);
            Assert.AreEqual(0, result.Elements.Count);
            Assert.IsNotNull(result.Elements);
        }
    }
}
