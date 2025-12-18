using System.Net.Http.Headers;

namespace GestaoLoja2.services
{
    //public class AddAuthenticationHandler
    public class JwtAuthenticationHandler : DelegatingHandler
    {
        private readonly TokenStorageService _tokenStorage;

        public JwtAuthenticationHandler(TokenStorageService tokenStorage)
        {
            _tokenStorage = tokenStorage;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            //obter token do storage service
            var token = _tokenStorage.GetToken();
            //se existe token válido, adicionar ao header authorization
            if (!string.IsNullOrEmpty(token))
            {
                //Formato: Authorization: Bearer eyJhGciOiJIUzI1NiIs....
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            //enviar pedido (agora com o header Authorization se houver token)
            return await base.SendAsync(request, cancellationToken);

        }

    }
}
