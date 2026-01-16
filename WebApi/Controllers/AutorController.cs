using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using AutoMapper;
using Aplication.DTOs;
using Aplication.UseCases;
using Domain.Entities;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private readonly IAutor autor;
        private readonly IMapper _mapper;
        private readonly CrearAutor _crearAutor;
        public AutorController(IAutor autor, IMapper mapper, CrearAutor crearAutor)
        {
            this.autor = autor;
            _mapper = mapper;
            _crearAutor = crearAutor;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var autores = await autor.All();

            if (!autores.Any())
            {
                return NotFound("No hay autores que listar");
            }

            var autoresDto = _mapper.Map<IEnumerable<AutorDTOs>>(autores);
            return Ok(autoresDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var autores = await autor.ObtenerId(id);
            if (autores == null)
            {
                return NotFound(new { mensaje = "El autor no existe" });
            }
            var autorDto = _mapper.Map<AutorDTOs>(autor);
            return Ok(autorDto);
        }

        //POST: UTILIZANDO CASO DE USO
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AutorDTOs autorDTO)
        {
            try
            {
                //Mapear DTO a entidad
                var autor = _mapper.Map<Autor>(autorDTO);

                ///Ejecutar el Use Case
                await _crearAutor.EjecutarAsync(autor);

                //Retornar resultado
                return CreatedAtAction(nameof(GetById), new {id = autor.Id }, autorDTO);
            }
            catch (ArgumentException ex)
            {
                // Manejo de validaciones del Use Case
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
