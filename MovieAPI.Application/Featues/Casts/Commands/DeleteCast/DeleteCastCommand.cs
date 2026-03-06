using AutoMapper;
using Core.Application.Pipelines.Authorization;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Services.Repositories;

public class DeleteCastCommand : IRequest<DeletedCastDto>
{
    public int Id { get; set; }



    public class DeleteCastCommandHandler : IRequestHandler<DeleteCastCommand, DeletedCastDto>
    {
        private readonly ICastRepository _castRepository;
        private readonly IMapper _mapper;
      
        public DeleteCastCommandHandler(ICastRepository castRepository, IMapper mapper)
                                       
        {
            _castRepository = castRepository;
            _mapper = mapper;
           
        }

        public async Task<DeletedCastDto> Handle(DeleteCastCommand request, CancellationToken cancellationToken)
        {
         
            Cast mappedCast = _mapper.Map<Cast>(request);
            Cast deletedCast = await _castRepository.DeleteAsync(mappedCast);
            DeletedCastDto deletedCastDto = _mapper.Map<DeletedCastDto>(deletedCast);
            return deletedCastDto;
        }
    }
}