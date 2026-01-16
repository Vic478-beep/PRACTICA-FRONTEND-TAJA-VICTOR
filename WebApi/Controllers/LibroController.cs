using Aplication.DTOs;
using Aplication.UseCases;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        private readonly ILibro libro;
        private readonly IMapper _mapper;
        private readonly CrearLibro _crearLibro;
        public LibroController(ILibro libro, IMapper mapper, CrearLibro crearLibro)
        {
            this.libro = libro;
            _mapper = mapper;
            _crearLibro = crearLibro;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libros = await libro.All();
            var librosDto = _mapper.Map<IEnumerable<LibroDTOs>>(libros);
            return Ok(librosDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var libros = await libro.ObtenerId(id);
            if (libros == null)
            {
                return NotFound(new { mensaje = "El libro no existe" });
            }
            var autorDto = _mapper.Map<AutorDTOs>(libro);
            return Ok(autorDto);
        }

        //POST: UTILIZANDO CASO DE USO
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LibroDTOs libroDTO)
        {
            try
            {
                //Mapear DTO a entidad
                var libro = _mapper.Map<Libro>(libroDTO);

                ///Ejecutar el Use Case
                await _crearLibro.EjecutarAsync(libro);

                //Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = libro.Id }, libroDTO);
            }
            catch (ArgumentException ex)
            {
                // Manejo de validaciones del Use Case
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
