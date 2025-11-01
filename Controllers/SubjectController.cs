using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSC_subjects.Models;
using SSC_subjects.Repository;

namespace SSC_subjects.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubject repository;

        public SubjectController(ISubject respository)
        {
            this.repository = respository;
        }
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var sub = await repository.GetAllAsync();
            return Ok(sub);
        }
        [HttpGet]
        [Route("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var sub = await repository.GetByIdAsync(id);
            if(sub == null)
            {
                return NotFound();
            }
            return Ok(sub);
        }
        [HttpPost]
        [Route("Add")]
        public async Task<IActionResult> Add(Subject sub)
        {
            await repository.AddAsync(sub);
            return Ok(sub);
        }
        [HttpPut]
        [Route("Update")]
        public async Task<IActionResult> Update(int id, Subject sub)
        {
            if (id != sub.SubId)
            {
                return BadRequest("ID mismatch");
            }
                

            var updated = await repository.UpdateAsync(id, sub);
            if (updated == null)
            {
                return NotFound();

            }

            return Ok(updated);



        }
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await repository.GetByIdAsync(id);

            if(existing == null)
            {
                return NotFound();
            }
            await repository.DeleteAsync(id);
            return Ok();
        }
    }
}
