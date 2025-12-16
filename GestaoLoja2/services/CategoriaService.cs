using GestaoLoja2.Entities;
using Microsoft.AspNetCore.Identity;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Rest;

namespace GestaoLoja2.services
{
    public class CategoriaService
    {
        private readonly HttpClient http;
        //private readonly ITokenProvider tokenProvider;

        public CategoriaService(IHttpClientFactory factory
                                //,ITokenProvider tokenProvider
                                )
        {
            http = factory.CreateClient("api");
            //this.tokenProvider = tokenProvider;
        }

        public async Task<IEnumerable<Categoria>> GetCategorias()
        {
            return await http.GetFromJsonAsync<IEnumerable<Categoria>>("api/Categorias");
        }

        public async Task<Categoria?> CreateCategoria(Categoria categoria)
        {
            var response = await http.PostAsJsonAsync("api/Categorias", categoria);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<Categoria>();
        }
    }
}
