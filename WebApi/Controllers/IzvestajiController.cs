using Application.Izvestaji.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/izvestaji")]
    [Authorize(Roles = "Admin")]
    public class IzvestajiController : ControllerBase
    {
        private readonly ISender sender;

        public IzvestajiController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpGet("fakture")]
        public async Task<IActionResult> GetFakture([FromQuery] GetIzvestajQuery query)
        {
            var rezultat = await sender.Send(query);
            return Ok(rezultat);
        }
    }
}