using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Aplication.DTOs;
using AutoMapper;

namespace Aplication.Mapping
{
    //El mapeador se encarga de que la entidad agarre el dto y los vincule
    //agarra a la entidad y al dto, para que lo vincule y de manera junta sin que el usuario
    //    se de cuenta de que hay un intermediario
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Autor, AutorDTOs>().ReverseMap();

            CreateMap<Libro, LibroDTOs>()
            .ForMember(dest => dest.Autor, opt => opt.MapFrom(src => src.Autor)).ReverseMap();

            CreateMap<Biblioteca, BibliotecaDTOs>().ReverseMap()
            .ForMember(dest => dest.Libro, opt => opt.MapFrom(src => src.Libro)).ReverseMap();
        }
    }
}
