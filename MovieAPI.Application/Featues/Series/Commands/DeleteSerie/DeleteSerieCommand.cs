using AutoMapper;
using Core.Application.Pipelines.Authorization;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Series.Dtos;
using MovieAPI.Application.Services.Repositories;

public class DeleteSerieCommand : IRequest<DeletedSerieDto>
{
    public int Id { get; set; }



    public class DeleteSerieCommandHandler : IRequestHandler<DeleteSerieCommand, DeletedSerieDto>
    {
        private readonly ISerieRepository _serieRepository;
        private readonly IMapper _mapper;
      
        public DeleteSerieCommandHandler(ISerieRepository serieRepository, IMapper mapper)
                                       
        {
            _serieRepository = serieRepository;
            _mapper = mapper;
           
        }

        public async Task<DeletedSerieDto> Handle(DeleteSerieCommand request, CancellationToken cancellationToken)
        {

            Serie mappedSerie = _mapper.Map<Serie>(request);
            Serie deletedSerie = await _serieRepository.DeleteAsync(mappedSerie);
            DeletedSerieDto deletedSerieDto = _mapper.Map<DeletedSerieDto>(deletedSerie);
            return deletedSerieDto;
        }
    }
}