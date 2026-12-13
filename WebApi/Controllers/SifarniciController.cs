using Application.Sifarnici.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/sifarnici")]
    public class SifarniciController : ControllerBase
    {
        private readonly ISender sender;

        public SifarniciController(ISender sender) {
            this.sender = sender;
        }
        [HttpGet("valute")]
        public async Task<IActionResult> GetValute()
        {
            var valute = await sender.Send(new GetValuteQuery());
            return Ok(valute);
        }

        [HttpGet]
        public async Task<IActionResult> GetSvi()
        {
            return Ok(await sender.Send(new GetSifarniciQuery()));
        }
    }
}
