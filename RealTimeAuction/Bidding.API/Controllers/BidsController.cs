using Bidding.Application.Features.Bids.Commands.PlaceBid;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bidding.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BidsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BidsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceBid([FromBody] PlaceBidCommand placeBidCommand)
        {
            bool isBidAccepted = await _mediator.Send(placeBidCommand);
            if (!isBidAccepted)
            {
                return BadRequest(new { Message = "Bid declined ! You must enter higher amount then the current bid." });
            }

            return Ok(new { Message = "Your bid accepted !" });
        }
    }
}
