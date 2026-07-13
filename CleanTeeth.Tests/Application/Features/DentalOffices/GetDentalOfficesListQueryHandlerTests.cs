
using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using CleanTeeth.Domain.Entities;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Application.Features.DentalOffices
{
    [TestClass]
    public class GetDentalOfficesListQueryHandlerTests
    {
        private IDentalOfficeRepository repository;
        private IUnitOfWork unitOfWork;
        private GetDentalOfficesListQueryHandler getDentalOfficesListQueryHandler;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IDentalOfficeRepository>();
            unitOfWork = Substitute.For<IUnitOfWork>();
            getDentalOfficesListQueryHandler = new GetDentalOfficesListQueryHandler(repository);
        }
        [TestMethod]
        public async Task Handle_WhenThereAreDentalOffices_ReturnsListOfThem()
        {
            List<DentalOffice> dentalOffices =
            [
              new("Dental Office A"),
              new("Dental Office B"),
            ];
            List<DentalOfficesListDTO> expected = dentalOffices.Select(d => new DentalOfficesListDTO
            {
                Id = d.Id,
                Name = d.Name,
            }).ToList();

            GetDentalOfficesListQuery query = new();
            repository.GetAll().Returns(dentalOffices);

            List<DentalOfficesListDTO> result = await getDentalOfficesListQueryHandler.Handle(query, CancellationToken.None);

            await repository.Received(1).GetAll();

            Assert.IsNotNull(result);
            Assert.AreEqual(expected.Count, result.Count);
            for (int i = 0; i < expected.Count; i++)
            {
                Assert.AreEqual(expected[i].Id, result[i].Id);
                Assert.AreEqual(expected[i].Name, result[i].Name);
            }
        }
        [TestMethod]
        public async Task Handle_DentalOfficeDoesNotExists_Throws()
        {
            List<DentalOffice> dentalOffices = [];

            GetDentalOfficesListQuery query = new();
            repository.GetAll().Returns(dentalOffices);

            List<DentalOfficesListDTO> result = await getDentalOfficesListQueryHandler.Handle(query, CancellationToken.None);
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }
    }
}
