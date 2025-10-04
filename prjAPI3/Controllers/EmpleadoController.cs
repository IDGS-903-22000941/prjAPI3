using Microsoft.AspNetCore.Mvc;
using prjAPI3.Data;
using prjAPI3.Models.catEmpleados;

namespace apiEmpleados.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;

        public EmpleadoController(clsCatEmpleadosData empleadoData)
        {
            _objEmpleadoData = empleadoData;
        }

        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<clsCatEmpleados> Lista = await _objEmpleadoData.ListaEmpleados();
            return StatusCode(StatusCodes.Status200OK, Lista);
        }

        [HttpGet("{IdEmpleado}")]
        public async Task<IActionResult> obtener(int IdEmpleado)
        {
            clsCatEmpleados? objEmpleado = await _objEmpleadoData.ObtenerEmpleado(IdEmpleado);

            if (objEmpleado == null || objEmpleado.intIdEmpleado == 0)
            {
                return NotFound(new { mensaje = $"Empleado con Id {IdEmpleado} no encontrado." });
            }

            return StatusCode(StatusCodes.Status200OK, objEmpleado);
        }

        [HttpPost]
        public async Task<IActionResult> crear([FromBody] clsCatEmpleados empleado)
        {
            bool respuesta = await _objEmpleadoData.CrearEmpleado(empleado);

            if (respuesta)
            {
                return StatusCode(StatusCodes.Status201Created, new { isSuccess = true });
            }

            return StatusCode(StatusCodes.Status500InternalServerError, new { isSuccess = false, mensaje = "No se pudo crear el empleado, revisa la información enviada o el log." });
        }

        [HttpPut]
        public async Task<IActionResult> editar([FromBody] clsCatEmpleados empleado)
        {
            bool respuesta = await _objEmpleadoData.EditarEmpleado(empleado);

            if (respuesta)
            {
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, mensaje = "Empleado actualizado." });
            }

            return StatusCode(StatusCodes.Status404NotFound, new { isSuccess = false, mensaje = $"Empleado con Id {empleado.intIdEmpleado} no encontrado o no se pudo actualizar." });
        }

        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> Eliminar(int IdEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EliminarEmpleado(IdEmpleado);

            if (respuesta)
            {
                return StatusCode(StatusCodes.Status204NoContent);
            }

            return StatusCode(StatusCodes.Status404NotFound, new { isSuccess = false, mensaje = $"Empleado con Id {IdEmpleado} no encontrado para eliminar." });
        }
    }
}