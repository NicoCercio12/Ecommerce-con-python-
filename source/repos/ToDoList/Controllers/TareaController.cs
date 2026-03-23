using Microsoft.AspNetCore.Mvc;
using ToDoList.DTO;
using ToDoList.Services;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareaController : ControllerBase
    {
        private readonly Services.TareaService tareaService;

        public TareaController(TareaService tareaService)
        {
            this.tareaService = tareaService;
        }

        [HttpGet("Lista")]
        public IActionResult ListarTareas()
        {
            var tareas = tareaService.TraerTareas();
            return Ok(tareas);
        }

        [HttpPost]

        public IActionResult Crear([FromBody] TareaRequestDTO tDto)
        {

            try
            {

                tareaService.AgregarTarea(tDto.Titulo, tDto.Descripcion, false, DateTime.Now);

            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }

            return Ok("Tarea creada con exito");

        }

        [HttpPut("{Id}")]

        public IActionResult Actualizar(int Id, [FromBody] TareaRequestDTO tDto)
        {
            try
            {

                tareaService.ActualizarTarea(Id, tDto.Titulo, tDto.Descripcion, tDto.Completada, DateTime.Now);

            }
            catch (Exception ex)

            {
                return BadRequest(ex.Message);
            }

            return Ok("Tarea actualizada con exito");
        }


        [HttpDelete ("{Id}")]

        public IActionResult Eliminar(int Id)
        {

            try
            {
                tareaService.EliminarTarea(Id);


            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok("Tarea eliminada con exito");

        }

    }
}
