using Application.Common.Model;
using Application.Common.Services.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api")]
    public class InsuredController : ControllerBase
    {
        private readonly IInsuredService _service;

        public InsuredController(IInsuredService service)
        {
            _service = service;
        }


        [HttpPost("Insert")]
        public async Task<IActionResult> Create([FromBody] InsuredDetail model)
        {
            var response = await _service.InsertInsuredDetails(model);
            return Ok(response);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> Update([FromBody] InsuredDetail model)
        {
            var response = await _service.UpdateInsuredDetails(model);
            return Ok(response);
        }

        [HttpDelete("[action]")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeleteInsuredDetails(id);
            return Ok(response);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetInsuredDetailsById(id);
            return Ok(response);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllInsuredDetails();
            return Ok(response);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetState()
        {
            var response = await _service.GetAllStates();
            return Ok(response);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllCities(int stateId)
        {
            var response = await _service.GetAllCities(stateId);
            return Ok(response);
        }
    }
}
