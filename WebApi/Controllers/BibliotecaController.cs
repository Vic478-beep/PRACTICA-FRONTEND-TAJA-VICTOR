using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Aplication.UseCases.BibliotecaServices;
using Domain.Interfaces;
using Aplication.DTOs;
using Domain.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BibliotecaController : ControllerBase
    {
        private readonly IBiblioteca _biblioteca;
        private readonly IMapper _mapper;
        private readonly CrearBiblioteca _crearBiblioteca;
        private readonly EditarBiblioteca _editarBiblioteca;
        private readonly EliminarBiblioteca _eliminarBiblioteca;

        public BibliotecaController(IBiblioteca biblioteca, IMapper mapper, CrearBiblioteca crearBiblioteca, EditarBiblioteca editarBiblioteca, EliminarBiblioteca eliminarBiblioteca)
        {
            _biblioteca = biblioteca;   
            _mapper = mapper;
            _crearBiblioteca = crearBiblioteca;
            _editarBiblioteca = editarBiblioteca;
            _eliminarBiblioteca = eliminarBiblioteca;
        }

        // GET: api/<BibliotecaController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bibliotecas = await _biblioteca.GetAll();
            if (!bibliotecas.Any())
            {
                return NotFound("No hay bibliotecas que listar");
            }
            var bibliotecasDto = _mapper.Map<IEnumerable<BibliotecaDTOs>>(bibliotecas);
            return Ok(bibliotecasDto);
        }

        // GET api/<BibliotecaController>/5
        [HttpGet("listar_biblioteca_por/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var biblioteca = await _biblioteca.GetById(id);
            if (biblioteca == null)
            {
                return NotFound(new { mensaje = "La biblioteca no existe" });
            }
            var bibliotecaDto = _mapper.Map<BibliotecaDTOs>(biblioteca);
            return Ok(bibliotecaDto);
        }

        // POST api/<BibliotecaController>
        [HttpPost("crear_biblioteca")]
        public async Task<IActionResult> Create([FromBody] BibliotecaDTOs bibliotecaDTO)
        {
            try
            {
                //Mapear DTO a entidad
                var biblioteca = _mapper.Map<Biblioteca>(bibliotecaDTO);
                ///Ejecutar el Use Case
                await _crearBiblioteca.EjecutarAsync(biblioteca);
                //Retornar resultado
                return CreatedAtAction(nameof(GetById), new { id = biblioteca.id }, bibliotecaDTO);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PUT api/<BibliotecaController>/5
        [HttpPut("actualizar_biblioteca/{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] BibliotecaDTOs bibliotecaDTO)
        {
            try
            {
                //Mapear DTO a entidad
                var biblioteca = _mapper.Map<Biblioteca>(bibliotecaDTO);
                biblioteca.id = id;
                ///Ejecutar el Use Case
                await _editarBiblioteca.EjecutarAsync(biblioteca);
                //Retornar resultado
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // DELETE api/<BibliotecaController>/5
        [HttpDelete("eliminar_biblioteca/{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                await _eliminarBiblioteca.EjecutarAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
