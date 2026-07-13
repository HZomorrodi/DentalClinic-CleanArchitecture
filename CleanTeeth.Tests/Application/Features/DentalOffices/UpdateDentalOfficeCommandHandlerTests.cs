using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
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
    public class UpdateDentalOfficeCommandHandlerTests
    {
        private IDentalOfficeRepository repository;
        private IUnitOfWork unitOfWork;
        private UpdateDentalOfficeCommandHandler updateDentalOfficeCommandHandler;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IDentalOfficeRepository>();
            unitOfWork = Substitute.For<IUnitOfWork>();
            updateDentalOfficeCommandHandler = new UpdateDentalOfficeCommandHandler(repository, unitOfWork);
        }
        [TestMethod]
        public async Task Handle_WhenDentalOfficeExists_EntityIsUpdatedAndPersisted()
        {
            DentalOffice dentalOffice = new DentalOffice("Dental Office A");
            repository.GetById(dentalOffice.Id).Returns(dentalOffice);

            UpdateDentalOfficeCommand command = new() { Id = dentalOffice.Id, Name = "Dental Office A Updated" };
            repository.Update(Arg.Any<DentalOffice>()).Throws<Exception>();

            await Assert.ThrowsExceptionAsync<Exception>(async () =>
            await updateDentalOfficeCommandHandler.Handle(command, CancellationToken.None));

            await unitOfWork.Received(1).RollBack();
        }
        [TestMethod]
        public async Task Handle_WhenThereIsAnExceptionUpdating_RollBackIsCalled()
        {
            DentalOffice dentalOffice = new DentalOffice("Dental Office A");
            repository.GetById(dentalOffice.Id).Returns(dentalOffice);

            UpdateDentalOfficeCommand command = new() { Id = dentalOffice.Id, Name = "Dental Office A Updated" };

            repository.Update(dentalOffice).Throws(new InvalidOperationException("Exception"));

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(async () =>
            await updateDentalOfficeCommandHandler.Handle(command, CancellationToken.None));

            await unitOfWork.Received(1).RollBack();
        }
        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public async Task Handle_WhenDentalOfficeNotExist_WeRollBack()
        {
            DentalOffice dentalOffice = new("Dental Office A");
            repository.GetById(dentalOffice.Id).ReturnsNull();

            UpdateDentalOfficeCommand command = new() { Id = dentalOffice.Id, Name = "Dental Office A Updated" };

            await updateDentalOfficeCommandHandler.Handle(command, CancellationToken.None);
        }
    }
}
