using MediatR;
using RSMS.Application.Features.RfidTags.Queries.GetRfidTags;

namespace RSMS.Application.Features.RfidTags.Queries.GetRfidTagByEpc;

public sealed record GetRfidTagByEpcQuery(string EPC) : IRequest<RfidTagDto>;
