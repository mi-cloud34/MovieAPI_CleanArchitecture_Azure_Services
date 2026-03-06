
using AutoMapper;
using Core.Application.Pipelines.Authorization;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Tags.Dtos;
using MovieAPI.Application.Services.Repositories;

public class DeleteTagCommand : IRequest<DeletedTagDto>
{
    public int Id { get; set; }



    public class DeleteTagCommandHandler : IRequestHandler<DeleteTagCommand, DeletedTagDto>
    {
        private readonly ITagRepository _tagRepository;
        private readonly IMapper _mapper;
      
        public DeleteTagCommandHandler(ITagRepository tagRepository, IMapper mapper)
                                       
        {
            _tagRepository = tagRepository;
            _mapper = mapper;
           
        }

        public async Task<DeletedTagDto> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
        {

            Tag mappedTag = _mapper.Map<Tag>(request);
            Tag deletedTag = await _tagRepository.DeleteAsync(mappedTag);
            DeletedTagDto deletedTagDto = _mapper.Map<DeletedTagDto>(deletedTag);
            return deletedTagDto;
        }
    }
}