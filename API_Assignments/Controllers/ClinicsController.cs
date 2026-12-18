using API_Assignments.DTOs.Clinics;
using API_Assignments.Entities;
using API_Assignments.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API_Assignments.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {
        // GET: api/clinics  --> Get all clinics

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Clinic>>> GetAll(CancellationToken ct = default)
        {
            var clinics = await clinicService.GetAllClinicsAsync(ct);
            return Ok(clinics);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct = default)
        {
            var clinic = await clinicService.GetByIdAsync(id, ct);
            if(clinic is null) return NotFound(); //404
            return Ok(clinic); //200
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new {id = clinic.Id}, clinic);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound(); //204 or 404
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await clinicService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound(); //204 or 404
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateClinicStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.ChangeStatusAsync(id, dto, ct);
            return result ? NoContent() : NotFound(); //204 or 404
        }
    }
}
