using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestAltamira.Models;
using TestAltamira.Models.Dtos;
using TestAltamira.Repository.IRepository;

namespace TestAltamira.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AplicacionController : ControllerBase
    {
        private readonly IAplicacionRepository _aplicacionRepository;
        private readonly IMapper _mapper;

        public AplicacionController(IAplicacionRepository aplicacionRepository, IMapper mapper)
        {
            _aplicacionRepository = aplicacionRepository;
            _mapper = mapper;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetAplicaciones()
        {
            var aplicaciones = _aplicacionRepository.GetAll();
            /*var aplicacionesDto = new List<AplicacionDto>();
            foreach (var aplicacion in aplicaciones)
            {
                aplicacionesDto.Add(_mapper.Map<AplicacionDto>(aplicacion));
            }*/

            var aplicacionesDto = _mapper.Map<List<AplicacionDto>>(aplicaciones);

            return Ok(aplicacionesDto);

        }


        [HttpGet("{id:int}", Name="GetAplicacion")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetAplicacion(int id)
        {
            var aplicacion = _aplicacionRepository.GetById(id);
            if (aplicacion == null)
            {
                return NotFound(new { ErrorDescripcion=$"La aplicacion con el Id {id} no existe" });
                
            }

            var aplicacionDto = _mapper.Map<AplicacionDto>(aplicacion);
            return Ok(aplicacionDto);

        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateAplicacion([FromBody] CreateAplicacionDto createAplicacionDto)
        {
            if(createAplicacionDto == null)
            {
                return BadRequest(ModelState);
            }

            if(_aplicacionRepository.existsByNombre(createAplicacionDto.Nombre))
            {
                ModelState.AddModelError("ErrorDescripcion", $"La aplicacion con el nombre {createAplicacionDto.Nombre} ya existe");
                return BadRequest(ModelState);
            }

            var aplicacion = _mapper.Map<Aplicacion>(createAplicacionDto);
            if(!_aplicacionRepository.Create(aplicacion))
            {
                ModelState.AddModelError("ErrorDescripcion", $"Algo salió mal al guardar el registro {aplicacion.Nombre}");
                return StatusCode(500, ModelState);
            }

            var aplicacionDto = _mapper.Map<AplicacionDto>(aplicacion);
            return CreatedAtRoute("GetAplicacion", new { id = aplicacion.IdAplicacion }, aplicacionDto);

        }



        [HttpPatch("{id:int}", Name="UpdateAplicacion")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateAplicacion(int id, [FromBody] CreateAplicacionDto updateAplicacionDto)
        {

            if (!_aplicacionRepository.existsById(id)){
                return NotFound(new { ErrorDescripcion = $"La aplicacion con el Id {id} no existe" });
            }


            if (updateAplicacionDto == null)
            {
                return BadRequest(ModelState);
            }

            if (_aplicacionRepository.existsByNombre(updateAplicacionDto.Nombre,id))
            {
                ModelState.AddModelError("ErrorDescripcion", $"La aplicacion con el nombre {updateAplicacionDto.Nombre} ya existe");
                return BadRequest(ModelState);
            }

            var aplicacion = _mapper.Map<Aplicacion>(updateAplicacionDto);
            aplicacion.IdAplicacion = id;

            if (!_aplicacionRepository.Update(aplicacion))
            {
                ModelState.AddModelError("ErrorDescripcion", $"Algo salió mal al actualizar el registro {aplicacion.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();

        }



        [HttpDelete("{id:int}", Name = "DeleteAplicacion")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult DeleteAplicacion(int id)
        {

            if (!_aplicacionRepository.existsById(id))
            {
                return NotFound(new { ErrorDescripcion = $"La aplicacion con el Id {id} no existe" });
            }

            var aplicacion = _aplicacionRepository.GetById(id);
            if (aplicacion==null)
            {
                return NotFound(new { ErrorDescripcion = $"La aplicacion con el Id {id} no existe" });
            }

            if (!_aplicacionRepository.Delete(aplicacion))
            {
                ModelState.AddModelError("ErrorDescripcion", $"Algo salió mal al eliminar el registro {aplicacion.Nombre}");
                return StatusCode(500, ModelState);
            }
            return NoContent();

        }
    }
}
