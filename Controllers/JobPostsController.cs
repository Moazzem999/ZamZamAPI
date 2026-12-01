using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZamZamAPI.Dtos.JobPost;
using ZamZamAPI.Services.Interfaces;

namespace ZamZamAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class JobPostsController(IJobPostsService jobPostsService) : ControllerBase
    {
        private readonly IJobPostsService jobPostsService = jobPostsService;

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] JobPostSearchDto searchDto)
        {
            var result = await jobPostsService.GetAll(searchDto);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetAllForDisplay")]
        public async Task<IActionResult> GetAllForDisplay()
        {
            var result = await jobPostsService.GetAllForDisplay();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await jobPostsService.GetById(id);
            return Ok(result);
        }

        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var result = await jobPostsService.GetByName(name);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] JobPostRequestDto dto)
        {
            var result = await jobPostsService.Create(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromForm] JobPostRequestDto dto)
        {
            var result = await jobPostsService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await jobPostsService.Delete(id);
            return Ok(result);
        }
    }
}
