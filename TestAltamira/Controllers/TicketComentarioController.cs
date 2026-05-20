using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestAltamira.Models;
using TestAltamira.Models.Dtos;
using TestAltamira.Repository;
using TestAltamira.Repository.IRepository;

namespace TestAltamira.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketComentarioController : ControllerBase
    {


        private readonly ITicketComentarioRepository _ticketComentarioRepository;
        private readonly ITicketRepository _ticketRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        private readonly IMapper _mapper;
        private readonly ILogger<TicketController> _logger;

        public TicketComentarioController(
            ITicketRepository ticketRepository,
                ITicketComentarioRepository ticketComentarioRepository,
                IUsuarioRepository usuarioRepository,
                IMapper mapper,
                ILogger<TicketController> logger
            )
        {
            _ticketRepository = ticketRepository;
            _ticketComentarioRepository = ticketComentarioRepository;
            _usuarioRepository = usuarioRepository;

            _mapper = mapper;
            _logger = logger;
        }



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetComentarios()
        {
            var comentarios = _ticketComentarioRepository.GetAll();
 

            var comentariosDtos = _mapper.Map<List<TicketComentarioDto>>(comentarios);

            return Ok(comentariosDtos);

        }


        [HttpGet("{id:int}", Name = "GetComentariosByTicketId")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetComentariosByTicketId(int id)
        {
            var comentarios = _ticketComentarioRepository.GetAllByTicketId(id);


            var comentariosDtos = _mapper.Map<List<TicketComentarioDto>>(comentarios);

            return Ok(comentariosDtos);

        }





        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateTicketComentario([FromBody] CreateTicketComentarioDto createTicketComentarioDto)
        {
            _logger.LogInformation("Iniciando creación de comentarioticket");
            if (createTicketComentarioDto == null)
            {
                return BadRequest(ModelState);
            }

            

            //VALIDAR SI EXISTE EL ticket
            _logger.LogInformation("validando si el ticket existe");
            if (!_ticketRepository.existsById(createTicketComentarioDto.IdTicket))
            {
                return NotFound(new { ErrorDescripcion = $"El ticket con el Id {createTicketComentarioDto.IdTicket} no existe" });
            }


            //validar si existe el usuario
            _logger.LogInformation("validando si el usuario  existe");
            var usuarioCreador = _usuarioRepository.GetById(createTicketComentarioDto.IdUsuario);


            if (usuarioCreador == null)
            {
                return NotFound(new { ErrorDescripcion = $"El usuario creador con el Id {createTicketComentarioDto.IdUsuario} no existe" });
            }


            _logger.LogInformation("creando comentario en el ticket ticket");
            var ticketComentario = _mapper.Map<TicketComentario>(createTicketComentarioDto);
            if (!_ticketComentarioRepository.Create(ticketComentario))
            {
                ModelState.AddModelError("ErrorDescripcion", $"Algo salió mal al guardar el comentarios ");
                return StatusCode(500, ModelState);
            }

            _logger.LogInformation("retornando respuesta");
            var ticketComentarioDto = _mapper.Map<TicketComentarioDto>(ticketComentario);
            return CreatedAtRoute("GetComentariosByTicketId", new { id = ticketComentarioDto.IdComentario }, ticketComentarioDto);

        }


    }
}
