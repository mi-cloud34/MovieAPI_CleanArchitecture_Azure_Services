using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Tags.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Tags.Queries.GetByIdTag;

public class GetByIdTagQuery : IRequest<TagDto>
{
    public int Id { get; set; }

    public class GetByIdTagQueryHandler : IRequestHandler<GetByIdTagQuery, TagDto>
    {
        private readonly ITagRepository _tagRepository;
        private readonly IMapper _mapper;
       
        public GetByIdTagQueryHandler(ITagRepository tagRepository, IMapper mapper
                                      )
        {
            _tagRepository =tagRepository;
            _mapper = mapper;
           
        }


        public async Task<TagDto> Handle(GetByIdTagQuery request, CancellationToken cancellationToken)
        {

            Tag? tag = await _tagRepository.GetAsync(b => b.Id == request.Id);
            TagDto tagDto = _mapper.Map<TagDto>(tag);
            return tagDto;
        }
    }
}