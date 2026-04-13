using MediatR;
using RSMS.Application.Features.RfidReaders.Queries.GetRfidReaders;

namespace RSMS.Application.Features.RfidReaders.Queries.GetRfidReaderById;

public sealed record GetRfidReaderByIdQuery(int Id) : IRequest<RfidReaderDto>;
