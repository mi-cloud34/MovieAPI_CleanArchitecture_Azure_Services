using AutoMapper;

using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Services.Repositories;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Casts.Commands.CreateCast
{
    public class CreateCastCommand : IRequest<CreatedCastDto>
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? Overview { get; set; }
        public string? Biography { get; set; }
        public int PhoneNumber { get; set; }
        public IFormFile? File { get; set; }
        public class CreateCastCommandHandler : IRequestHandler<CreateCastCommand, CreatedCastDto>
        {
            ICastRepository _castRepository;
            private readonly IMapper _mapper;
            
            public CreateCastCommandHandler(ICastRepository castRepository, IMapper mapper)
            {
                _castRepository = castRepository;
                _mapper = mapper;
               

            }

            public async Task<CreatedCastDto> Handle(CreateCastCommand request, CancellationToken cancellationToken)
            {
                Cast mappedCast = _mapper.Map<Cast>(request);

                 
                 await _castRepository.AddAsync(mappedCast);
                 
                CreatedCastDto createdCastDto = _mapper.Map<CreatedCastDto>(mappedCast);
                return createdCastDto;

            }
        }
    }
}
