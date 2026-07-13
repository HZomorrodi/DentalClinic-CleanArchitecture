using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Domain.Entities;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Application.Features.DentalOffices
{
    [TestClass]
    public class GetDentalOfficeDetailQueryHandlerTests
    {
        private IDentalOfficeRepository repository;
        private IUnitOfWork unitOfWork;
        private GetDentalOfficeDetailQueryHandler getDentalOfficeDetailQueryHandler;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IDentalOfficeRepository>();
            unitOfWork = Substitute.For<IUnitOfWork>();
            getDentalOfficeDetailQueryHandler = new GetDentalOfficeDetailQueryHandler(repository);
        }
        [TestMethod]
        public async Task Handle_ValidOfficeExists_ReturnsIt()
        {
            DentalOffice dentalOffice = new("Dental Office A");
            GetDentalOfficeDetailQuery query = new() { Id = dentalOffice.Id };
            repository.GetById(dentalOffice.Id).Returns(dentalOffice);

            GetDentalOfficeDetailDTO result = await getDentalOfficeDetailQueryHandler.Handle(query, CancellationToken.None);

            await repository.Received(1).GetById(Arg.Any<Guid>());

            Assert.IsNotNull(result);
            Assert.AreEqual(dentalOffice.Id, result.Id);
            Assert.AreEqual(dentalOffice.Name, result.Name);
        }
        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public async Task Handle_DentalOfficeDoesNotExists_Throws()
        {
            Guid id = Guid.CreateVersion7();
            GetDentalOfficeDetailQuery query = new() { Id = id };
            repository.GetById(id).ReturnsNull();

            GetDentalOfficeDetailDTO result = await getDentalOfficeDetailQueryHandler.Handle(query, CancellationToken.None);
        }
    }
}
