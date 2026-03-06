using AutoMapper;
using Core.Application.Pipelines.Authorization;

using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Movies.Dtos;
using MovieAPI.Application.Services.Repositories;

public class DeleteMovieCommand : IRequest<DeletedMovieDto>
{
    public int Id { get; set; }



    public class DeleteMovieCommandHandler : IRequestHandler<DeleteMovieCommand, DeletedMovieDto>
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;
      
        public DeleteMovieCommandHandler(IMovieRepository movieRepository, IMapper mapper)
                                       
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
           
        }

        public async Task<DeletedMovieDto> Handle(DeleteMovieCommand request, CancellationToken cancellationToken)
        {
         
            Movie mappedMovie = _mapper.Map<Movie>(request);
            Movie deletedMovie = await _movieRepository.DeleteAsync(mappedMovie);
            DeletedMovieDto deletedMovieDto = _mapper.Map<DeletedMovieDto>(deletedMovie);
            return deletedMovieDto;
        }
    }
}