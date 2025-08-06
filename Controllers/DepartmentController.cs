using CRMBackend.DTOs;
using CRMBackend.Models;
using CRMBackend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRMBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly DepartmentService _service;

        public DepartmentController(DepartmentService service)
        {
            _service = service;
        }

        // GET: api/Department?page=1
        [HttpGet]
        public async Task<IActionResult> GetPagedDepartments([FromQuery] int page = 1)
        {
            var data = await _service.GetDepartmentsAsync(page);
            return Ok(data);
        }

        // GET: api/Department/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartment(Guid id)
        {
            var dept = await _service.GetByIdAsync(id);
            if (dept == null)
                return NotFound();

            return Ok(dept);
        }

        // POST: api/Department
        //[HttpPost]
        //public async Task<IActionResult> CreateDepartment([FromBody] Departmentmaster model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var result = await _service.CreateAsync(model);
        //    return CreatedAtAction(nameof(GetDepartment), new { id = result.Departmentid }, result);
        //}
   
        [HttpPost]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDTO dto)

        {
            var model = new Departmentmaster
            {
                Departmentid = dto.DepartmentId,
                Departmentname = dto.DepartmentName,
                Departmentno = dto.DepartmentNo,
                Departmenttype = dto.DepartmentType,
                Parentdepartmentid = dto.ParentDepartmentId,
                Departmentidentification = dto.DepartmentIdentification,
                Modifyby = dto.ModifyBy,
                Modifydate = dto.ModifyDate,
                Modifyat = dto.ModifyAt,
                Createdby = dto.CreatedBy,
                Createdat = dto.CreatedAt
            };
            var result = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(GetDepartment), new { id = result.Departmentid }, result);
        }


        // PUT: api/Department/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(Guid id, [FromBody] DepartmentDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateAsync(id, model);
            if (!updated)
                return NotFound();

            //return Ok(updatedEntity); // returns 200 + JSON body

            return NoContent();
        }


        // DELETE: api/Department/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
