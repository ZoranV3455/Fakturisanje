using Application.Fakture.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/fakture")]
    public class FaktureController : ControllerBase
    {
        private readonly ISender sender;

        public FaktureController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Kreiraj([FromBody] CreateFakturaCommand command)
        {
            var id = await sender.Send(command);
            return Created($"/api/fakture/{id}", id);
        }
    }
}
