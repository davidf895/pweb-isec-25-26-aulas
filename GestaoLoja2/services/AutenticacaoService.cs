using Microsoft.AspNetCore.Authentication.BearerToken;

namespace GestaoLoja2.services
{
    public class AutenticacaoService
    {
        private readonly HttpClient http;

        public AutenticacaoService(IHttpClientFactory factory)
        {
            http = factory.CreateClient("api");
        }

        public async Task<HttpResponseMessage> Login(string email, string password)
        {
            var loginData = new
            {
                Email = email,
                Password = password
            };

            var result = await http.PostAsJsonAsync("/Identity/Login", loginData);

            if(result.IsSuccessStatusCode)
            {
                var responseToken = await result.Content.ReadFromJsonAsync<TokenResponse>();
                Console.WriteLine(responseToken?.accessToken.ToString());
                //guardar token no local storage
            }
            
            return result;
        }
    }

    internal class TokenResponse
    {
        public string accessToken {  get; set; }
        public string tokenType {  get; set; }
        public string refreshToken {  get; set; }
        public int expiresIn {  get; set; }
    }
}
