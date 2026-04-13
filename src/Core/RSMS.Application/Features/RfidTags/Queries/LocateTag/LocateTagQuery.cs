using MediatR;

namespace RSMS.Application.Features.RfidTags.Queries.LocateTag;

public sealed record LocateTagQuery(string EPC) : IRequest<TagLocationDto>;
