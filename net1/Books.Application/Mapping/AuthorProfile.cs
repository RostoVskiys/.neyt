using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Books.Application.DTOs.AuthorDTOs;
using Books.Domain.Entities;

namespace Books.Application.Mapping;

public class AuthorProfile : Profile
{
    public AuthorProfile()
    {
        CreateMap<AuthorDto, AuthorEntity>();
        CreateMap<AuthorCreateDto, AuthorEntity>();

        CreateMap<AuthorEntity, AuthorReadDto>()
           .ForMember(
               dest => dest.BooksId,
               opt => opt.MapFrom(src => src.Books == null
                   ? new List<int>()
                   : src.Books.Select(book => book.Id).ToList()));
    }
}
