using LogiTrack.Data.Repositories;
using LogiTrack.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogiTrack.Core.Exceptions;

namespace LogiTrack.Business.Services
{
    public class LogisticsService
    {
        private readonly ShipmentRepository _repo;
        public LogisticsService(ShipmentRepository repo) => _repo = repo;

        public async Task AssignShipmentAsync(Shipment shipment, string driverLicenseType)
        {
            // 1. KURAL: Boş varış noktası olamaz
            if (string.IsNullOrWhiteSpace(shipment.Destination))
                throw new LogisticsException("Sevkiyat varış noktası boş olamaz!");

            // 2. KURAL: Ağırlık negatif veya 0 olamaz
            if (shipment.Weight <= 0)
                throw new LogisticsException("Sevkiyat ağırlığı 0'dan büyük olmalıdır!");

            // 3. KURAL (Kritik Algoritma): Ağır vasıta kontrolü
            // Eğer yük 20 tondan fazlaysa şoförün ehliyeti mutlaka 'E' olmalı.
            if (shipment.Weight > 20 && driverLicenseType != "E")
            {
                throw new LogisticsException($"Yetersiz Ehliyet! {shipment.Weight} tonluk yük için 'E' sınıfı ehliyet gerekir. Şoförün ehliyeti: {driverLicenseType}");
            }

            // Her şey tamamsa kaydet
            await _repo.AddAsync(shipment);
        }

        public async Task<IEnumerable<Shipment>> GetDetailedShipmentListAsync()
        {
            // Veriyi çekiyoruz, ilerde burada filtreleme mantıkları (pagination vb.) kurabiliriz
            return await _repo.GetAllWithDriversAsync();
        }

    }
}
