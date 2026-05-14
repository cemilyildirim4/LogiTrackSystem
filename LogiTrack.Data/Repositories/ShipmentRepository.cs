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

  

        public async Task<IEnumerable<Shipment>> GetAllShipmentsAsync()
        {
            
            const string sql = "SELECT * FROM shipments";
            using var conn = CreateConnection();

            // Dapper'a bu veriyi Shipment nesnesine çevirmesini söylüyoruz
            return await conn.QueryAsync<Shipment>(sql);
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

        public async Task<IEnumerable<Shipment>> GetAllWithDriversAsync()
        {
            // Yorum satırlarını sildik ve sorguyu parçalara böldük (Daha güvenli)
            const string sql = @"
        SELECT 
            s.id, s.destination, s.weight, s.status, s.driver_id as DriverId,
            d.id as DriverIdSep, 
            d.first_name as FirstName, 
            d.last_name as LastName, 
            d.license_type as LicenseType, 
            d.is_active as IsActive
        FROM shipments s 
        LEFT JOIN drivers d ON s.driver_id = d.id";

            using var conn = CreateConnection();

            var result = await conn.QueryAsync<Shipment, Driver, Shipment>(
                sql,
                (shipment, driver) =>
                {
                    shipment.Driver = driver;
                    return shipment;
                },
                splitOn: "DriverIdSep"
            );

            return result;
        }
    }
}
