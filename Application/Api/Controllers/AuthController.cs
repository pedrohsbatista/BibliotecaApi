using BibliotecaApi.Application.Api.Responses;
using BibliotecaApi.UseCases.Login;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BibliotecaApi.Application.Api.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuthController(IConfiguration configuration) : Controller
    {
        private readonly LoginUC _loginUC = new LoginUC();

        [HttpPost]
        [SwaggerOperation(Summary = "Realiza o login")]
        [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(ApiResponse<string>))]
        [SwaggerResponse(StatusCodes.Status400BadRequest)]       
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                var secretKey = configuration["Jwt:Key"]!;
                var result = await _loginUC.Login(loginRequest, secretKey);
                return Ok(ApiResponse<string>.Ok(result));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.Falha("Erro ao realizar login: " + ex.Message));
            }
        }
    }
}