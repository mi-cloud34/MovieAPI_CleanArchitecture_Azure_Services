using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Services.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.RelatedMovies.Commands.UpdateRelatedMovie
{
    public  class UpdateRelatedMovieCommand:IRequest<UpdatedRelatedMovieDto>
    {
        public int RelatedMovieId { get; set; }
        public int MovieId { get; set; }
        public double SimilarityScore { get; set; }
        public class UpdateRelatedMovieCommandHandler : IRequestHandler<UpdateRelatedMovieCommand, UpdatedRelatedMovieDto>
        {
            private readonly IRelatedMovieRepository _relatedMovieRepository;
            private readonly IMapper _mapper;
            public UpdateRelatedMovieCommandHandler(IRelatedMovieRepository relatedMovieRepository,IMapper mapper)
            {
                    _relatedMovieRepository = relatedMovieRepository;
                   _mapper = mapper;
            }

            public async Task<UpdatedRelatedMovieDto> Handle(UpdateRelatedMovieCommand request, CancellationToken cancellationToken)
            {
                RelatedMovie mappedRelatedMovie = _mapper.Map<RelatedMovie>(request);
                await _relatedMovieRepository.UpdateAsync(mappedRelatedMovie);
                UpdatedRelatedMovieDto updatedRelatedMovieDto = _mapper.Map<UpdatedRelatedMovieDto>(mappedRelatedMovie);
                return updatedRelatedMovieDto;
            }
        }
    }
}
