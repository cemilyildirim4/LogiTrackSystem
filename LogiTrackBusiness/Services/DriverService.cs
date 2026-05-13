using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogiTrack.Data.Repositories;
using LogiTrack.Core.Entities;
using LogiTrack.Core.Exceptions;

namespace LogiTrack.Business.Services
{
    public class DriverService
    {
        private readonly DriverRepository _repo;
        public DriverService(DriverRepository repo) => _repo = repo;

        public async Task RegisterDriverAsync(Driver driver)
        {
            if (string.IsNullOrWhiteSpace(driver.FirstName) || string.IsNullOrWhiteSpace(driver.LastName))
                throw new LogisticsException("Şoför adı ve soyadı boş bırakılmaz!");

            if (driver.LicenseType.Length > 2)
                throw new LogisticsException("Geçersiz ehliyet tipi! (Örn: A, B, E, CE) ");

            await _repo.AddAsync(driver);
        }
    }
}
