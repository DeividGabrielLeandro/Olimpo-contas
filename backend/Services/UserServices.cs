using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Npgsql;

namespace backend.Services
{
    public class UserServices
    {
        private readonly NpgsqlDataSource banco;

        public UserServices(NpgsqlDataSource banco)
        {
            this.banco = banco;
        }
    }
}