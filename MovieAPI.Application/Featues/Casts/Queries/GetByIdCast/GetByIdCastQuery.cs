using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Casts.Queries.GetByIdCast;

public class GetByIdCastQuery : IRequest<CastDto>
{
    public int Id { get; set; }

    public class GetByIdCastQueryHandler : IRequestHandler<GetByIdCastQuery, CastDto>
    {
        private readonly ICastRepository _castRepository;
        private readonly IMapper _mapper;
       
        public GetByIdCastQueryHandler(ICastRepository castRepository, IMapper mapper
                                      )
        {
            _castRepository = castRepository;
            _mapper = mapper;
           
        }


        public async Task<CastDto> Handle(GetByIdCastQuery request, CancellationToken cancellationToken)
        {
          
            Cast casts = await _castRepository.GetAsync(b => b.Id == request.Id);
            CastDto castDto = _mapper.Map<CastDto>(casts);
            return castDto;
        }
    }
}