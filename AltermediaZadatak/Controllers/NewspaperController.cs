using AltermediaZadatak.Commands.AddUserCommand;
using AltermediaZadatak.Commands.CreateNewpaperCommand;
using AltermediaZadatak.Commands.EditNewspaperCommand;
using AltermediaZadatak.Commands.StartEditCommand;
using AltermediaZadatak.Dto;
using AltermediaZadatak.Queries.GetAllNewspapersQuery;
using AltermediaZadatak.Queries.GetNewspaperByIdQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltermediaZadatak.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NewspaperController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly AltermediaDbContext _context;

        public NewspaperController(IMediator mediator, AltermediaDbContext context)
        {
            _mediator = mediator;
            _context = context;
        }

        [HttpPost("addUser")]
        public async Task<IActionResult> AddUser([FromBody] UserDto userDto)
        {
            try
            {
                return Ok(await _mediator.Send(new AddUserCommand(userDto.email)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("createNewspaper")]
        public async Task<IActionResult> CreateNewspaper([FromBody] CreateNewspaperDto newspaper)
        {
            try
            {
                return Ok(await _mediator.Send(new CreateNewspaperCommand(newspaper)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("getAllNewspapers")]
        public async Task<IActionResult> GetAllNewspapers()
        {
            try
            {
                return Ok(await _mediator.Send(new GetAllNewspaperQuery()));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("getNewspaperById")]
        public async Task<IActionResult> GetNewspaperById([FromQuery] string id)
        {
            try
            {
                return Ok(await _mediator.Send(new GetNewspaperByIdQuery(id)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("startEdit")]
        public async Task<IActionResult> StartEdit([FromBody] StartEditDto dto)
        {
            try
            {
                return Ok(await _mediator.Send(new StartEditCommand(dto)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("editNewspaper")]
        public async Task<IActionResult> EditNewspaper([FromBody] EditDto dto)
        {
            try
            {
                return Ok(await _mediator.Send(new EditNewspaperCommand(dto)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("cancelEdit")]
        public async Task<IActionResult> CancelEdit([FromQuery] string newspaperId)
        {
            var newspaperLock = await _context.NewspaperLocks.Where(npl => npl.NewspaperId == newspaperId).FirstOrDefaultAsync();

            if (newspaperLock == null)
                return BadRequest("Newspaper isnt locked");

            _context.NewspaperLocks.Remove(newspaperLock);
            await _context.SaveChangesAsync();

            return Ok("canceled");
        }
    }
}
