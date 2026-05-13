using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using Dapper;
using System.Data;
using LogiTrack.Core.Entities;

namespace LogiTrack.Data.Repositories
{
    public class ShipmentRepository
    {
        private readonly string _connectionString;
        public ShipmentRepository(string conn) => _connectionString = conn;

        private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

        public async Task<IEnumerable<Shipment>> GetAllWithDriversAsync()
        {
            const string sql = @"
                select s.* , d.*
                from shipments s
                left join drivers d on s.driver_id = d.id
            ";

            using var conn = CreateConnection();
            return await conn.QueryAsync<Shipment, Driver, Shipment>(sql,
                   (shipment, driver) =>
                   {
                       shipment.Driver = driver;
                       return shipment;
                   }, splitOn: "id");
        }

        public async Task AddAsync(Shipment shipment)
        {
            const string sql = @"
                insert into shipments (driver_id, destination, weight, status, created_at)
                values (@DriverId, @Destination, @Weight, @Status, @CreatedAt)
            ";
            using var conn = CreateConnection();
            await conn.ExecuteAsync(sql, shipment);
        }
    }
}
