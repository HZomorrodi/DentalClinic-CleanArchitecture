using CleanTeeth.API.DTOs.Patients;
using CleanTeeth.API.Utilities;
using CleanTeeth.Application.Features.Patients.Commands.CreatePatient;
using CleanTeeth.Application.Features.Patients.Commands.DeletePatient;
using CleanTeeth.Application.Features.Patients.Commands.UpdatePatient;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientDetail;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientsList;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Application.Utilities.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDetailDTO>> Get(Guid id)
        {
            PatientDetailQuery command = new() { Id = id };
            PatientDetailDTO result = await mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ActionResult<List<GetPatientsListDTO>>> Get([FromQuery] GetPatientsListQuery query)
        {
            PaginatedDTO<GetPatientsListDTO> result = await mediator.Send(query);
            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);
            return result.Elements;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreatePatientsDTO createPatientsDTO)
        {
            // ✅ Read UserId from claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("User ID not found in token");

            var userId = userIdClaim.Value;  // As string
                                             // or parse to Guid
            var userIdGuid = Guid.Parse(userIdClaim.Value);
            CreatePatientCommand command = new()
            {
                Name = createPatientsDTO.Name,
                Email = createPatientsDTO.Email,
            };
            await mediator.Send(command);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UpdatePatientsDTO updatePatientsDTO)
        {
            UpdatePatientCommand command = new()
            {
                Id = id,
                Name = updatePatientsDTO.Name,
                Email = updatePatientsDTO.Email,
            };
            await mediator.Send(command);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            DeletePatientCommand command = new()
            {
                Id = id
            };
            await mediator.Send(command);
            return NoContent();
        }
    }
}
