using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
using CleanTeeth.Domain.Entities;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReturnsExtensions;

namespace CleanTeeth.Tests.Application.Features.DentalOffices
{
    [TestClass]
    public class DeleteDentalOfficeCommandHandlerTest
    {
        private IDentalOfficeRepository repository;
        private IUnitOfWork unitOfWork;
        private DeleteDentalOfficeCommandHandler deleteDentalOfficeCommandHandler;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IDentalOfficeRepository>();
            unitOfWork = Substitute.For<IUnitOfWork>();
            deleteDentalOfficeCommandHandler = new DeleteDentalOfficeCommandHandler(repository, unitOfWork);
        }
        [TestMethod]
        public async Task Handle_ValidCommand_ReturnsDentalOfficeId()
        {
            DentalOffice dentalOffice = new DentalOffice("Dental Office A");
            repository.GetById(dentalOffice.Id).Returns(dentalOffice);
            DeleteDentalOfficeCommand command = new() { Id = dentalOffice.Id };

            await deleteDentalOfficeCommandHandler.Handle(command, CancellationToken.None);

            await repository.Received(1).Delete(dentalOffice);
            await unitOfWork.Received(1).Commit();
        }
        [TestMethod]
        public async Task Handle_WhenThereIsAnExceptionUpdating_RollBackIsCalled()
        {
            DentalOffice dentalOffice = new DentalOffice("Dental Office A");
            repository.GetById(dentalOffice.Id).Returns(dentalOffice);

            DeleteDentalOfficeCommand command = new() { Id = dentalOffice.Id };

            repository.Delete(dentalOffice).Throws(new InvalidOperationException("Exception"));

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(async () =>
            await deleteDentalOfficeCommandHandler.Handle(command, CancellationToken.None));

            await unitOfWork.Received(1).RollBack();
        }

        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public async Task Handle_WhenDentalOfficeNotExist_WeRollBack()
        {
            DentalOffice dentalOffice = new("Dental Office A");
            repository.GetById(dentalOffice.Id).ReturnsNull();

            DeleteDentalOfficeCommand command = new() { Id = dentalOffice.Id };

            await deleteDentalOfficeCommandHandler.Handle(command, CancellationToken.None);
        }
    }
}
