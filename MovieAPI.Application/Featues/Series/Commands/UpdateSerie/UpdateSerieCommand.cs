using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Featues.Series.Dtos;
using MovieAPI.Application.Services.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Series.Commands.UpdateSerie
{
    public class UpdateSerieCommand : IRequest<UpdatedSerieDto>
    {
        
        public class UpdateSerieCommandHandler : IRequestHandler<UpdateSerieCommand, UpdatedSerieDto>
        {
            private readonly ISerieRepository _serieRepository;
            private readonly IMapper _mapper;
            public UpdateSerieCommandHandler(ISerieRepository serieRepository, IMapper mapper)
            {
                _serieRepository = serieRepository;
                _mapper = mapper;
            }

            public async Task<UpdatedSerieDto> Handle(UpdateSerieCommand request, CancellationToken cancellationToken)
            {
                Serie mappedSerie = _mapper.Map<Serie>(request);
                await _serieRepository.UpdateAsync(mappedSerie);
                UpdatedSerieDto updatedSerieDto = _mapper.Map<UpdatedSerieDto>(mappedSerie);
                return updatedSerieDto;
            }
        }
    }
}
