using AutoMapper;
using RSMS.Application.Features.TagReads.Queries.GetTagReads;
using RSMS.Domain.Entities;

namespace RSMS.Application.Features.TagReads;

public sealed class TagReadMappingProfile : Profile
{
    public TagReadMappingProfile()
    {
        CreateMap<TagRead, TagReadDto>();
    }
}
