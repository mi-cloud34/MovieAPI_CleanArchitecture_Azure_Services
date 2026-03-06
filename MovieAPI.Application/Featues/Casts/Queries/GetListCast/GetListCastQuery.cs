using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Casts.Queries.GetListCast;

public class GetListCastQuery : IRequest<CastListModel>
{

    public class GetListCastQueryHandler : IRequestHandler<GetListCastQuery, CastListModel>
    {
        private readonly ICastRepository _castRepository;
        private readonly IMapper _mapper;

        public GetListCastQueryHandler(ICastRepository castRepository, IMapper mapper)
        {
            _castRepository = castRepository;
            _mapper = mapper;
        }

        public async Task<CastListModel> Handle(GetListCastQuery request, CancellationToken cancellationToken)
        {
            List<Cast?> casts = (List<Cast?>)await _castRepository.GetAllAsync();
            CastListModel mappedCastListModel = _mapper.Map<CastListModel>(casts);
            return mappedCastListModel;
        }
    }
}