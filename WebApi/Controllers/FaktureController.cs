using Application.Fakture.Commands;
using Application.Fakture.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/fakture")]
    [Authorize(Roles = "Admin,Korisnik")]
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
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var faktura = await sender.Send(new GetFakturaByIdQuery(id));
            if (faktura == null)
                return NotFound();
            return Ok(faktura);
        }
    }
}
