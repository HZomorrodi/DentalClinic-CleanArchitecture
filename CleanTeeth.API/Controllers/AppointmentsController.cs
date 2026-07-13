using CleanTeeth.API.DTOs.Appointments;
using CleanTeeth.Application.Features.Appointments.Commands.CompleteAppointment;
using CleanTeeth.Application.Features.Appointments.Commands.CreateAppointment;
using CleanTeeth.Application.Features.Appointments.Commands.SendAppointmentReminder;
using CleanTeeth.Application.Features.Appointments.Queries.GetAppointmentDetail;
using CleanTeeth.Application.Features.Appointments.Queries.GetAppointmentsList;
using CleanTeeth.Application.Utilities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;

        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentDetailDTO>> Get(Guid id)
        {
            AppointmentDetailQuery query = new() { Id = id };
            return await mediator.Send(query);
        }

        [HttpGet]
        public async Task<ActionResult<List<AppointmentsListDTO>>> Get([FromQuery] AppointmentsListQuery query)
        {
            return await mediator.Send(query);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateAppointmentDTO createAppointmentDTO)
        {
            CreateAppointmentCommand command = new()
            {
                PatientId = createAppointmentDTO.PatientId,
                DentistId = createAppointmentDTO.DentistId,
                DentalOfficeId = createAppointmentDTO.DentalOfficeId,
                Start = createAppointmentDTO.Start,
                End = createAppointmentDTO.End,
            };
            await mediator.Send(command);
            return Ok();
        }
       
        [HttpPost("{id}/Complete")]
        public async Task<IActionResult> Complete(Guid id)
        {
            CompleteAppointmentCommand command = new()
            {
                Id = id,
            };
            await mediator.Send(command);
            return NoContent();
        }
    }
}
