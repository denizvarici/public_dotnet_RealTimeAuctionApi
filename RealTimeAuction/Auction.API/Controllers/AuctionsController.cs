using Auction.Application.Features.Auctions.Commands.CreateAuction;
using Auction.Application.Features.Auctions.Queries.GetAuctions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auction.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuctionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuctionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAuctions()
        {
            var query = new GetAuctionsQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuction([FromBody] CreateAuctionCommand command)
        {
            var auctionId = await _mediator.Send(command);

            return CreatedAtAction(nameof(CreateAuction), new { id = auctionId }, auctionId);
        }
    }
}
