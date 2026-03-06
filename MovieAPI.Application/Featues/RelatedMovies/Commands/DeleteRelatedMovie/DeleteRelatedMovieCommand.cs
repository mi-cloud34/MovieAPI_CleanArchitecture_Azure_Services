using AutoMapper;
using Core.Application.Pipelines.Authorization;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Services.Repositories;

public class DeleteRelatedMovieCommand : IRequest<DeletedRelatedMovieDto>
{
    public int Id { get; set; }



    public class DeleteRelatedMovieCommandHandler : IRequestHandler<DeleteRelatedMovieCommand, DeletedRelatedMovieDto>
    {
        private readonly IRelatedMovieRepository _relatedMovieRepository;
        private readonly IMapper _mapper;
      
        public DeleteRelatedMovieCommandHandler(IRelatedMovieRepository relatedMovieRepository, IMapper mapper)
                                       
        {
            _relatedMovieRepository = relatedMovieRepository;
            _mapper = mapper;
           
        }

        public async Task<DeletedRelatedMovieDto> Handle(DeleteRelatedMovieCommand request, CancellationToken cancellationToken)
        {

            RelatedMovie mappedRelatedMovie = _mapper.Map<RelatedMovie>(request);
            RelatedMovie deletedRelatedMovie = await _relatedMovieRepository.DeleteAsync(mappedRelatedMovie);
            DeletedRelatedMovieDto deletedRelatedMovieDto = _mapper.Map<DeletedRelatedMovieDto>(deletedRelatedMovie);
            return deletedRelatedMovieDto;
        }
    }
}