using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Application.Featues.Series.Dtos;
namespace MovieAPI.Application.Featues.Series.Commands.CreateSerie
{
    public class CreateSerieCommand : IRequest<CreatedSerieDto>
    {
        public string Title { get; set; }
        public string CoverImageUrl { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public DateTime FirstAirDate { get; set; }
        public int CreatedYear { get; set; }
        public int? AverageEpisodeDuration { get; set; }
        public int SeasonCount { get; set; }
        public int EpisodeCount { get; set; }
        public string Status { get; set; }
        public int CategoryId { get; set; }


        public class CreateSerieCommandHandler : IRequestHandler<CreateSerieCommand, CreatedSerieDto>
        {
            ISerieRepository _serieRepository;
            private readonly IMapper _mapper;
            private readonly DbContext _baseDbContext;

            public CreateSerieCommandHandler(ISerieRepository serieRepository, IMapper mapper,DbContext dbContext)
            {
                _serieRepository = serieRepository;
                _mapper = mapper;
                _baseDbContext = dbContext;

            }

            public async Task<CreatedSerieDto> Handle(CreateSerieCommand request, CancellationToken cancellationToken)
            {
                Serie mappedSerie = _mapper.Map<Serie>(request);

                
                _baseDbContext.AddAsync(mappedSerie);

                CreatedSerieDto createdSerieDto = _mapper.Map<CreatedSerieDto>(mappedSerie);
                return createdSerieDto;

            }
        }
    }
}
