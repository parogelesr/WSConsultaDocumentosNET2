using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CD_CapaNegocio;
using CD_CapaEntidad;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using CD_CapaDatos;
using System.Diagnostics;

namespace Service.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DocumentoController : ControllerBase
    {
        private readonly Procesa _procesa;  

        public DocumentoController(Procesa procesa)  
        {
            _procesa = procesa;
        }

        [HttpGet("rest")]
        public IActionResult GetRest()
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        [HttpPost("obtener")]
        public async Task<IActionResult> Obtener([FromBody] Peticion peticion)
        {
            try
            {
                var mensaje = await _procesa.GetDocument(peticion);  // Usamos la instancia inyectada
                return Ok(mensaje);
            }
            catch (Exception ex)
            {
                return BadRequest(new Mensaje { codigo = "0", mensaje = ex.Message });
            }
        }

        //[HttpPost("obtener-pdf")]
        //public async Task<IActionResult> ObtenerPdf([FromBody] Peticion peticionPdf)
        //{
        //    var procesa = new Procesa(_funcionesDian);
        //    var mensaje = await procesa.ConsultarAWS(peticionPdf);
        //    return Ok(JsonConvert.SerializeObject(mensaje));
        //}
    }
}
