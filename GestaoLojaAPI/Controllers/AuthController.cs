using Azure.Core;
using GestaoLojaAPI.Data;
using GestaoLojaAPI.Entities.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GestaoLojaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private UserManager<ApplicationUser> _userManager;
        private RoleManager<IdentityRole> _roleManager;
        private SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            //obter chave secreta do appsetings.json
            var jwtKey = _configuration["JWT:Key"] ?? throw new InvalidOperationException("JWT key não configurada");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            //configurar algoritmo de assinatura (HMAC-SHA256)
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //criar claims (informações do utilizador no token)
            //claims são dados que viajam dentro do token JWT

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            //obter todas as roles do Utilizador para depois
            //adicionar às claims

            var userRoles = await _userManager.GetRolesAsync(user);
            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            //criar o token JWT
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        //criar um metodo post para autenticação dos utilizadores
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto loginData)
        {
            //verificar se o modelo de dados não é válido
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //tentar autenticar o utilizador
            //verificar se existe o utilizador, usando o email
            var user = await _userManager.FindByEmailAsync(loginData.Email);
            if (user == null)
            {
                return Unauthorized(new { message = "Email ou password inválidos" });
            }

            //verificar password
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginData.Password, false);
            if (!result.Succeeded)
            {
                return Unauthorized(new { message = "Email ou password inválidos" });
            }

            //se tudo correr bem, gerar token e devolver
            var token = await GenerateJwtToken(user);
            
            return Ok(new AuthResponseDto
                {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresIn = 3600,
                Email = user.Email ?? string.Empty
            });
        }
    }


}
