namespace GestaoLoja2.services
{
    public class TokenStorageService
    {
        private string? _token;
        private DateTime? _expirationTime;

        public void SetToken(string token, int expiresIn)
        {
            _token = token;
            _expirationTime = DateTime.UtcNow.AddSeconds(expiresIn);
        }
        public string? GetToken()
        {
            //verifica se o totem existe e ainda não expirou
            if (_token != null && _expirationTime.HasValue && DateTime.UtcNow < _expirationTime)
            {
                return _token;
            }

            //token expirado ou nao existe - limpar
            ClearToken();
            return null;
        }

        public bool IsTokenValid()
        {
            return GetToken() != null;
        }
        public void ClearToken()
        {
            _token = null;
            _expirationTime = null;
        }
    }
}
