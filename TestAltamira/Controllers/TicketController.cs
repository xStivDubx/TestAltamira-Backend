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
    public class TicketController : ControllerBase
    {

        private readonly ITicketRepository _ticketRepository;
        private readonly IAplicacionRepository _aplicacionRepository;
        private readonly IUsuarioRepository _usuarioRepository;


        private readonly IMapper _mapper;
        private readonly ILogger<TicketController> _logger;


        public TicketController(ITicketRepository ticketRepository, IAplicacionRepository aplicacionRepository,IUsuarioRepository usuarioRepository, IMapper mapper, ILogger<TicketController> logger)
        {
            _ticketRepository = ticketRepository;
            _aplicacionRepository = aplicacionRepository;
            _usuarioRepository = usuarioRepository;

            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetTickets()
        {
            var tickets = _ticketRepository.GetAll();
         

            var ticketsDto = _mapper.Map<List<TicketDto>>(tickets);

            return Ok(ticketsDto);

        }




        [HttpGet("filtrar")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetTicketsFiltrados([FromQuery] TicketFiltroDto filtro)
        {
            var tickets = _ticketRepository.GetTicketsFiltrados(filtro);

            var ticketsDto = _mapper.Map<List<TicketDto>>(tickets);

            return Ok(ticketsDto);
        }


        [HttpGet("{id:int}", Name = "GetTicket")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetTicket(int id)
        {
            _logger.LogInformation("Iniciando consulta de ticket");
            var ticket = _ticketRepository.GetById(id);
            if (ticket == null)
            {
                _logger.LogInformation("el ticket no fue encontrado");
                return NotFound(new { ErrorDescripcion = $"El ticket con el Id {id} no existe" });

            }

            _logger.LogInformation("retornando ticket con dto");
            var ticketDto = _mapper.Map<TicketDto>(ticket);
            return Ok(ticketDto);

        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateTicket([FromBody] CreateTicketDto createTicketDto)
        {
            _logger.LogInformation("Iniciando creación de ticket");
            if (createTicketDto == null)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("validando campos fijos");
            createTicketDto.Tipo = createTicketDto.Tipo.ToUpper().Trim();
            //validar que el campo de tipo sea incidente o solicitud
            if (createTicketDto.Tipo != "INCIDENTE" && createTicketDto.Tipo != "SOLICITUD")
            {
                return BadRequest(new { ErrorDescripcion = $"el tipo solo acepta los valores INCIDENTE O SOLICITUD" });
            }

            createTicketDto.Prioridad = createTicketDto.Prioridad.ToUpper().Trim();
            if(createTicketDto.Prioridad != "ALTA" && createTicketDto.Prioridad != "MEDIA" && createTicketDto.Prioridad != "BAJA" && createTicketDto.Prioridad != "CRITICA")
            {
                return BadRequest(new { ErrorDescripcion = $"la prioridad solo acepta los valores ALTA, MEDIA, BAJA o CRITICA" });
            }



            _logger.LogInformation("validando si el titulo esta repetido");
            if (_ticketRepository.existsByTitulo(createTicketDto.Titulo))
            {
                ModelState.AddModelError("ErrorDescripcion", $"El Ticket con el nombre {createTicketDto.Titulo} ya existe");
                return BadRequest(ModelState);
            }

            //VALIDAR SI EXISTE LA APLICACION
            _logger.LogInformation("validando si la aplicación existe");
            if (!_aplicacionRepository.existsById(createTicketDto.IdAplicacion))
            {
                return NotFound(new { ErrorDescripcion = $"La aplicación con el Id {createTicketDto.IdAplicacion} no existe" });
            }


            //validar si existen los usuarios creador y asignado
            _logger.LogInformation("validando si el usuario creador existe");
            var usuarioCreador = _usuarioRepository.GetById(createTicketDto.IdUsuarioCreador);
            

            if(usuarioCreador == null)
            {
                return NotFound(new { ErrorDescripcion = $"El usuario creador con el Id {createTicketDto.IdUsuarioCreador} no existe" });
            }

            if(usuarioCreador.Rol!= "USUARIO")
            {
                return BadRequest(new { ErrorDescripcion = $"El usuario creador con el Id {createTicketDto.IdUsuarioCreador} no tiene el rol de USUARIO" });
            }


            //validar el usuario asignado
            _logger.LogInformation("validando si el usuario asignado existe");
            var usuarioAsignado = _usuarioRepository.GetById(createTicketDto.IdUsuarioAsignado ?? 0);

            if (usuarioAsignado == null)
            {
                return NotFound(new { ErrorDescripcion = $"El usuario asignado con el Id {createTicketDto.IdUsuarioAsignado} no existe" });
            }

            if(usuarioAsignado.Rol != "TECNICO")
            {
                return BadRequest(new { ErrorDescripcion = $"El usuario asignado con el Id {createTicketDto.IdUsuarioAsignado} no tiene el rol de TECNICO" });
            }


            _logger.LogInformation("creando ticket");
            var ticket = _mapper.Map<Ticket>(createTicketDto);
            if (!_ticketRepository.Create(ticket))
            {
                ModelState.AddModelError("ErrorDescripcion", $"Algo salió mal al guardar el registro {ticket.Titulo}");
                return StatusCode(500, ModelState);
            }

            _logger.LogInformation("retornando respuesta");
            var ticketDto = _mapper.Map<TicketDto>(ticket);
            return CreatedAtRoute("GetTicket", new { id = ticket.IdTicket }, ticketDto);

        }



        [HttpPatch("{id:int}", Name = "UpdateTicket")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateTicket(int id, [FromBody] CreateTicketDto updateTicketDto)
        {
            _logger.LogInformation("Iniciando actualizacion de ticket");

            if (updateTicketDto == null)
            {
                return BadRequest(ModelState);
            }

            var ticketExist = _ticketRepository.GetById(id);

            if (ticketExist == null)
            {
                return NotFound(new { ErrorDescripcion = $"El ticket con el Id {id} no existe" });
            }

            _logger.LogInformation("validando campos fijos");

            updateTicketDto.Tipo = updateTicketDto.Tipo.ToUpper().Trim();

            if (updateTicketDto.Tipo != "INCIDENTE" && updateTicketDto.Tipo != "SOLICITUD")
            {
                return BadRequest(new { ErrorDescripcion = "el tipo solo acepta los valores INCIDENTE O SOLICITUD" });
            }

            updateTicketDto.Prioridad = updateTicketDto.Prioridad.ToUpper().Trim();

            if (updateTicketDto.Prioridad != "ALTA" &&
                updateTicketDto.Prioridad != "MEDIA" &&
                updateTicketDto.Prioridad != "BAJA" &&
                updateTicketDto.Prioridad != "CRITICA")
            {
                return BadRequest(new { ErrorDescripcion = "la prioridad solo acepta los valores ALTA, MEDIA, BAJA o CRITICA" });
            }

            _logger.LogInformation("validando si el titulo esta repetido");

            if (_ticketRepository.existsByTitulo(updateTicketDto.Titulo, id))
            {
                ModelState.AddModelError("ErrorDescripcion", $"El Ticket con el nombre {updateTicketDto.Titulo} ya existe");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("validando si la aplicación existe");

            if (!_aplicacionRepository.existsById(updateTicketDto.IdAplicacion))
            {
                return NotFound(new { ErrorDescripcion = $"La aplicación con el Id {updateTicketDto.IdAplicacion} no existe" });
            }

            _logger.LogInformation("validando si el usuario creador existe");

            var usuarioCreador = _usuarioRepository.GetById(updateTicketDto.IdUsuarioCreador);

            if (usuarioCreador == null)
            {
                return NotFound(new { ErrorDescripcion = $"El usuario creador con el Id {updateTicketDto.IdUsuarioCreador} no existe" });
            }

            if (usuarioCreador.Rol != "USUARIO")
            {
                return BadRequest(new { ErrorDescripcion = $"El usuario creador con el Id {updateTicketDto.IdUsuarioCreador} no tiene el rol de USUARIO" });
            }

            _logger.LogInformation("validando si el usuario asignado existe");

            var usuarioAsignado = _usuarioRepository.GetById(updateTicketDto.IdUsuarioAsignado ?? 0);

            if (usuarioAsignado == null)
            {
                return NotFound(new { ErrorDescripcion = $"El usuario asignado con el Id {updateTicketDto.IdUsuarioAsignado} no existe" });
            }

            if (usuarioAsignado.Rol != "TECNICO")
            {
                return BadRequest(new { ErrorDescripcion = $"El usuario asignado con el Id {updateTicketDto.IdUsuarioAsignado} no tiene el rol de TECNICO" });
            }

            _logger.LogInformation("actualizando ticket");

            var estadoActual = ticketExist.Estado;

            _mapper.Map(updateTicketDto, ticketExist);

            ticketExist.IdTicket = id;
            ticketExist.Estado = estadoActual;

            if (!_ticketRepository.Update(ticketExist))
            {
                ModelState.AddModelError("ErrorDescripcion", $"Algo salió mal al actualizar el registro {ticketExist.Titulo}");
                return StatusCode(500, ModelState);
            }

            _logger.LogInformation("retornando respuesta");

            return NoContent();
        }




        [HttpPatch("{id:int}/estado", Name = "UpdateTicketStatus")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateTicketStatus(int id, [FromBody] UpdateTicketEstadoDto updateTicketEstadoDto)
        {
            _logger.LogInformation("Iniciando actualización de estado de ticket");

            if (updateTicketEstadoDto == null)
            {
                return BadRequest(new { ErrorDescripcion = "La información enviada es requerida" });
            }

            _logger.LogInformation("validando existencia del ticket");
            var ticketExist = _ticketRepository.GetById(id);

            if (ticketExist == null)
            {
                return NotFound(new { ErrorDescripcion = $"El ticket con el Id {id} no existe" });
            }

            _logger.LogInformation("validando existencia del usuario");
            var usuario = _usuarioRepository.GetById(updateTicketEstadoDto.IdUsuario);

            if (usuario == null)
            {
                return NotFound(new { ErrorDescripcion = $"El usuario con el Id {updateTicketEstadoDto.IdUsuario} no existe" });
            }

            var estadoActual = ticketExist.Estado.ToUpper().Trim();
            var rolUsuario = usuario.Rol.ToUpper().Trim();

            string estadoNuevo;
            string rolUsuarioPermitido;

            _logger.LogInformation("validando logica de estados");
            if (estadoActual == "ABIERTO")
            {
                estadoNuevo = "EN_PROGRESO";
                rolUsuarioPermitido = "TECNICO";
            }
            else if (estadoActual == "EN_PROGRESO")
            {
                estadoNuevo = "RESUELTO";
                rolUsuarioPermitido = "TECNICO";
            }
            else if (estadoActual == "RESUELTO")
            {
                estadoNuevo = "CERRADO";
                rolUsuarioPermitido = "USUARIO";
            }
            else
            {
                return BadRequest(new
                {
                    ErrorDescripcion = $"El ticket con el Id {id} se encuentra en estado {estadoActual} y no se puede actualizar"
                });
            }

            _logger.LogInformation("validando rol del usuario");
            if (rolUsuario != rolUsuarioPermitido)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    ErrorDescripcion = $"El rol {rolUsuario} no tiene permiso para cambiar el ticket de {estadoActual} a {estadoNuevo}"
                });
            }

            ticketExist.Estado = estadoNuevo;

            _logger.LogInformation("actualizando estado del ticket");
            if (!_ticketRepository.Update(ticketExist))
            {
                ModelState.AddModelError("ErrorDescripcion", $"Algo salió mal al actualizar el estado del ticket {ticketExist.Titulo}");
                return StatusCode(500, ModelState);
            }

            _logger.LogInformation("Estado del ticket actualizado correctamente");

            return NoContent();
        }




    }

}
