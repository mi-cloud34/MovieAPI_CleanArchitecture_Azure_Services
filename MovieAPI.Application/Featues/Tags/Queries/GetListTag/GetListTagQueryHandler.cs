using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Tags.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Tags.Queries.GetListTag;

public class GetListTagQuery : IRequest<TagListModel>
{

    public class GetListTagQueryHandler : IRequestHandler<GetListTagQuery, TagListModel>
    {
        private readonly ITagRepository _tagRepository;
        private readonly IMapper _mapper;

        public GetListTagQueryHandler(ITagRepository tagRepository, IMapper mapper)
        {
            _tagRepository = tagRepository;
            _mapper = mapper;
        }

        public async Task<TagListModel> Handle(GetListTagQuery request, CancellationToken cancellationToken)
        {
            List<Tag?> conservations = (List<Tag?>)await _tagRepository.GetAllAsync();
            TagListModel mappedTagListModel = _mapper.Map<TagListModel>(conservations);
            return mappedTagListModel;
        }
    }
}