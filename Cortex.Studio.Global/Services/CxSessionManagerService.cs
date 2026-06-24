using Cortex.Studio.Global.Classes.Session;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Services
{
    public static class CxSessionManagerService
    {
        private static UserContext _currentUser;
        private static DomainContext _currentDomain;
        private static AuthToken _currentToken;

        public static UserContext CurrentUser => _currentUser;
        public static DomainContext CurrentDomain => _currentDomain;

        private static string SessionFilePath => Path.Combine(PathProvider.AppData, "session.dat");

        public static void IniciarSessao(UserContext user, DomainContext domain, AuthToken token)
        {
            _currentUser = user;
            _currentDomain = domain;
            _currentToken = token;

            SalvarSessaoNoDisco();
        }

        private static void SalvarSessaoNoDisco()
        {
            var sessionData = new
            {
                User = _currentUser,
                Domain = _currentDomain,
                Token = _currentToken
            };

            string json = JsonConvert.SerializeObject(sessionData);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(json);

            // Criptografa o Token usando a conta do Windows atual (DPAPI)
            byte[] cipherTextBytes = ProtectedData.Protect(plainTextBytes, null, DataProtectionScope.CurrentUser);

            File.WriteAllBytes(SessionFilePath, cipherTextBytes);
        }

        public static bool TentarRestaurarSessao()
        {
            if (!File.Exists(SessionFilePath)) return false;

            try
            {
                byte[] cipherTextBytes = File.ReadAllBytes(SessionFilePath);

                // Descriptografa
                byte[] plainTextBytes = ProtectedData.Unprotect(cipherTextBytes, null, DataProtectionScope.CurrentUser);
                string json = Encoding.UTF8.GetString(plainTextBytes);

                var sessionData = JsonConvert.DeserializeAnonymousType(json, new
                {
                    User = new UserContext(),
                    Domain = new DomainContext(),
                    Token = new AuthToken()
                });

                _currentUser = sessionData.User;
                _currentDomain = sessionData.Domain;
                _currentToken = sessionData.Token;

                return !_currentToken.IsExpired;
            }
            catch
            {
                // Se a chave do Windows mudar ou o arquivo corromper, força novo login
                File.Delete(SessionFilePath);
                return false;
            }
        }
    }
}
