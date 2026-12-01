using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZamZamAPI.Dtos.JobApplicant;
using ZamZamAPI.Services.Interfaces;

namespace ZamZamAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class JobApplicantsController(IJobApplicantsService jobApplicantsService) : ControllerBase
    {
        private readonly IJobApplicantsService jobApplicantsService = jobApplicantsService;

        [HttpGet("GetAllByJobPostId")]
        public async Task<IActionResult> GetAllByJobPostId([FromQuery] JobApplicantSearchDto searchDto)
        {
            var result = await jobApplicantsService.GetAllByJobPostId(searchDto);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] JobApplicantRequestDto dto)
        {
            var result = await jobApplicantsService.Create(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await jobApplicantsService.Delete(id);
            return Ok(result);
        }
    }
}
