using CleanTeeth.API.DTOs.DentalOffices;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DentalOfficesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;

        [HttpGet("{id}")]
        public async Task<ActionResult<GetDentalOfficeDetailDTO>> Get(Guid id)
        {
            GetDentalOfficeDetailQuery command = new() { Id = id };
            GetDentalOfficeDetailDTO dentalOffice = await mediator.Send(command);
            return dentalOffice;
        }
        [HttpGet()]
        public async Task<ActionResult<List<DentalOfficesListDTO>>> Get()
        {
            GetDentalOfficesListQuery command = new();
            List<DentalOfficesListDTO> dentalOfficesList = await mediator.Send(command);
            return dentalOfficesList;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateDentalOfficesDTO createDentalOfficesDTO)
        {
            CreateDentalOfficeCommand command = new() { Name = createDentalOfficesDTO.Name };
            await mediator.Send(command);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UpdateDentalOfficesDTO updateDentalOfficesDTO)
        {
            UpdateDentalOfficeCommand command = new() { Id = id, Name = updateDentalOfficesDTO.Name };
            await mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            DeleteDentalOfficeCommand command = new() { Id = id };
            await mediator.Send(command);
            return NoContent();
        }
    }
}
