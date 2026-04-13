using MediatR;

namespace RSMS.Application.Features.RfidReaders.Commands.DeleteReader;

public sealed record DeleteReaderCommand(int Id) : IRequest;
