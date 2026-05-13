using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using LogiTrack.Core.Entities;
using Npgsql;
using System.Data;

namespace LogiTrack.Data.Repositories
{
    public class DriverRepository
    {
        private readonly string _connectionString;
        public DriverRepository(string conn)=> _connectionString = conn;

        private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

        public async Task AddAsync(Driver driver)
        {
            const string sql = @"
                insert into drivers (first_name , last_name , license_type , is_active)
                values (@FirstName , @LastName , @LicenseType , @IsActive)  
            ";
            using var conn = CreateConnection();
            await conn.ExecuteAsync(sql, driver);
        }
    }
}
