using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Npgsql;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using backend.Services;

namespace backend.Services
{
    public class UserServices
    {
        private readonly NpgsqlDataSource banco;

        public UserServices(NpgsqlDataSource banco)
        {
            this.banco = banco;
        }

        public async Task<bool> CreateAccont(string name, string email, string password)
        {
            await using var conn = await banco.OpenConnectionAsync();

           var clear_sql = @"DELETE FROM users
                  WHERE email_verified = false
                    AND (created_at < now() - INTERVAL '1 day' OR lower(email) = lower(@email))";

            await using var command = new NpgsqlCommand(clear_sql, conn);
            command.Parameters.AddWithValue("email", email);

            await command.ExecuteNonQueryAsync();

           var sql = @"INSERT INTO users (name, email, password_hash)
            VALUES (@name, @email, @password_hash) RETURNING id";

            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("password_hash", HashServices.CreateHash(password));
            comando.Parameters.AddWithValue("name", name);
            comando.Parameters.AddWithValue("email", email);

            int lines = await comando.ExecuteNonQueryAsync();
            return lines > 0;
        }
    }
}