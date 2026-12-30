using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services
{
    public class HashServices
    {
         public static string CreateHash(string password)
        {
            string password_hash = BCrypt.Net.BCrypt.HashPassword(password, 11);
            return password_hash;
        }

        /// <summary>
        /// Verifica se uma senha em texto plano corresponde a um hash previamente salvo.
        /// </summary>
        /// <param name="password">A senha em texto plano informada pelo usuário.</param>
        /// <param name="results">O objeto que contém o hash salvo no banco de dados.</param>
        /// <returns><c>true</c> se a senha for válida e corresponder ao hash; caso contrário, <c>false</c>.</returns>
        public static bool VerifyHash(string password, object results)
        {
            // Converte o objeto recuperado (ex: retorno de consulta do banco) para string contendo o hash.
            string savedPassword = results.ToString()!;

            // Compara a senha digitada com o hash armazenado para validar a autenticação.
            bool validPassword = BCrypt.Net.BCrypt.Verify(password, savedPassword);

            return validPassword;
        }
    }
}