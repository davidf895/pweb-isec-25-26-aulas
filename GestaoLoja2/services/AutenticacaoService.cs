using Microsoft.AspNetCore.Authentication.BearerToken;
using System.Text.Json;

namespace GestaoLoja2.services
{
    public class AutenticacaoService
    {
        private readonly HttpClient http;
        private readonly TokenStorageService _tokenStorage;
        public AutenticacaoService(IHttpClientFactory factory, TokenStorageService tokenStorage)
        {
            http = factory.CreateClient("api");
            _tokenStorage = tokenStorage;
        }

        public async Task<LoginResult> Login(string email, string password)
        {
            var loginData = new
            {
                Email = email,
                Password = password
            };

            try
            {
                //enviar pedido post para /api/auth/login
                //var result = await http.PostAsJsonAsync("/Identity/Login", loginData);
                var result = await http.PostAsJsonAsync("/api/Auth", loginData);
                if (result.IsSuccessStatusCode)
                {
                    var json = await result.Content.ReadAsStringAsync();
                    var authResponse = JsonSerializer.Deserialize<TokenResponse>(json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    if (authResponse != null && !string.IsNullOrEmpty(authResponse.accessToken))
                    {
                        _tokenStorage.SetToken(authResponse.accessToken, authResponse.expiresIn);

                        Console.WriteLine("---------------------------");
                        Console.WriteLine("login efetuado com sucesso!");
                        Console.WriteLine("Token recebido: " + authResponse.accessToken.Substring(0,20)+ "...");
                        Console.WriteLine("Tipo do token: {0}", authResponse.tokenType );
                        Console.WriteLine("Expira em (segundos): {0}", authResponse.expiresIn);
                        Console.WriteLine("Email: {0}", authResponse.Email);
                        Console.WriteLine("---------------------------");

                        return new LoginResult
                        {
                            Success = true,
                            Message = "Login efetuado com sucesso!",
                            Email = authResponse.Email
                        };
                    }
                }
                return new LoginResult
                {
                    Success = false,
                    Message = "Email ou password inválidos!"
                };

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro no login: " + ex.Message);
                return new LoginResult
                {
                    Success = false,
                    Message ="Erro ao efetuar login: " + ex.Message
                };
            }   
        }
    }

    internal class TokenResponse
    {
        public string accessToken {  get; set; }
        public string tokenType {  get; set; }
        public string refreshToken {  get; set; }
        public int expiresIn {  get; set; }
        public string Email {  get; set; }
    }

    public class LoginResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Email { get; set; }
    }
}
