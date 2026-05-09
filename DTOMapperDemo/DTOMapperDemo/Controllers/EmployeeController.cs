using DTOMapperDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DTOMapperDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }


        //MANUAL MAPPING ENDPOINT
        [HttpGet("manual-mapper")]
        public IActionResult GetManualMapping()
        {
            var result = _service.GetEmployeeManual();
            return Ok(result);
        }

        //AUTO MAPPER ENDPOINT
        [HttpGet("auto-mapper")]
        public IActionResult GetAutoMapper()
        {
            var result = _service.GetEmployeeAutoMapper();
            return Ok(result);   
        }
    }
}
