using MediatR;

namespace RSMS.Application.Features.RfidTags.Commands.DeactivateTag;

public sealed record DeactivateTagCommand(string EPC) : IRequest;
