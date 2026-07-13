using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Domain.Entities;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Tests.Application.Features.DentalOffices
{
    [TestClass]
    public class CreateDentalOfficeCommandHandlerTests
    {
        private IDentalOfficeRepository repository;
        private IUnitOfWork unitOfWork;
        private CreateDentalOfficeCommandHandler createDentalOfficeCommandHandler;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IDentalOfficeRepository>();
            unitOfWork = Substitute.For<IUnitOfWork>();
            createDentalOfficeCommandHandler = new CreateDentalOfficeCommandHandler(repository, unitOfWork);
        }
        [TestMethod]
        public async Task Handle_ValidCommand_ReturnsDentalOfficeId()
        {
            CreateDentalOfficeCommand command = new() { Name = "Dental Office A" };
            DentalOffice dentalOffice = new DentalOffice("Dental Office A");
            repository.Add(Arg.Any<DentalOffice>()).Returns(dentalOffice);

            Guid result = await createDentalOfficeCommandHandler.Handle(command, CancellationToken.None);

            await repository.Received(1).Add(Arg.Any<DentalOffice>());
            await unitOfWork.Received(1).Commit();
            Assert.AreEqual(dentalOffice.Id, result);
        }
        [TestMethod]
        public async Task Handle_WhenTheresAnError_WeRollBack()
        {
            CreateDentalOfficeCommand command = new() { Name = "Dental Office A" };

            repository.Add(Arg.Any<DentalOffice>()).Throws<Exception>();

            await Assert.ThrowsExceptionAsync<Exception>(async () =>
            await createDentalOfficeCommandHandler.Handle(command, CancellationToken.None));

            await unitOfWork.Received(1).RollBack();
        }
        
    }
}
