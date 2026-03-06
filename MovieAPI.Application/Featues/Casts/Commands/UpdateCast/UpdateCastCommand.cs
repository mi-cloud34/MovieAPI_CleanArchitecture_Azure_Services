using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Services.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace MovieAPI.Application.Featues.Casts.Commands.UpdateCast
{
    public class UpdateCastCommand:IRequest<UpdatedCastDto>
    {
        public int CastId { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? Overview { get; set; }
        public string? Biography { get; set; }
        public int PhoneNumber { get; set; }

        public class UpdateCastCommandHandler : IRequestHandler<UpdateCastCommand, UpdatedCastDto>
        {
            public readonly ICastRepository _castRepository;
            public readonly IMapper _mapper;
            public UpdateCastCommandHandler(ICastRepository castRepository,IMapper mapper)
            {
                _castRepository = castRepository;   
                _mapper = mapper;
                
            }
            public async Task<UpdatedCastDto> Handle(UpdateCastCommand request, CancellationToken cancellationToken)
            {
                Cast mappedCast = _mapper.Map<Cast>(request);
                 await    _castRepository.UpdateAsync(mappedCast);
                UpdatedCastDto updateDto = _mapper.Map<UpdatedCastDto>(mappedCast);
                return updateDto;
            }
        }
    }
}
