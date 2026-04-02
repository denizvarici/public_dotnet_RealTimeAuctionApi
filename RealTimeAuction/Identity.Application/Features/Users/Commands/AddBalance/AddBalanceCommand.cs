using MediatR;

namespace Identity.Application.Features.Users.Commands.AddBalance;

public record AddBalanceCommand(string UserId, decimal Amount) : IRequest<(bool Success, string Message, decimal NewBalance)>;