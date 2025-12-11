using Microsoft.AspNetCore.Mvc;
using System;


namespace IdentityVerificationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IdentityController : ControllerBase
    {
        private readonly IIdentityCheckService _service;

        public IdentityController(IIdentityCheckService service)
        {
            _service = service;
        }

        [HttpPost("check")]
        public IActionResult Check([FromBody] IdentityRequest request)
        {
            if (request == null) return BadRequest("Request inválido.");

            var response = _service.Analyze(request);
            return Ok(response);
        }
    }
}
