using LogiTrack.Core.Entities;
using LogiTrack.Data.Repositories;
using LogiTrack.Core.Exceptions;
using LogiTrack.Business.Services;
using LogiTrack.Core.Enums;

namespace LogiTrack.ConsoleUI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string connString = "Host=localhost;Database=LogiDB;Username=postgres;Password=1234";
            var repo = new ShipmentRepository(connString);
            var service = new LogisticsService(repo);

            var driverRepo = new DriverRepository(connString);
            var driverService = new DriverService(driverRepo);

            Console.WriteLine("--- LogiTrack Console UI ---");

            Console.WriteLine("Yapmak istediğiniz işlemi seçin:");
            Console.WriteLine("1. Şoför Ekle");
            Console.WriteLine("2. Sevkiyat Ekle");

            var tercih = Console.ReadLine();

            switch (tercih) { 
                
                case "1":
                    await SoforEkleUI(driverService);
                    break;
                case "2":
                    await SevkiyatEkleUI(service, driverRepo);
                    break;
            
            }

            async Task SoforEkleUI(DriverService service)
            {
                Console.Clear();
                Console.WriteLine("--- YENİ ŞOFÖR KAYDI ---");

                try
                {
                    var yeniSofor = new Driver();

                    Console.WriteLine("Adı: ");
                    yeniSofor.FirstName = Console.ReadLine();

                    Console.WriteLine("Soyadı: ");
                    yeniSofor.LastName = Console.ReadLine();

                    Console.WriteLine("Ehliyet Tipi (A, B, E...): ");
                    yeniSofor.LicenseType = Console.ReadLine()?.ToUpper();

                    yeniSofor.IsActive = true;

                    await service.RegisterDriverAsync(yeniSofor);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nŞoför başarıyla kaydedildi!");
                }
                catch (LogisticsException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nUYARI: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n SİSTEM HATASI: {ex.Message}");
                }
                finally
                {
                    Console.ResetColor();
                    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                }
            }
            async Task SevkiyatEkleUI(LogisticsService logisticService, DriverRepository driverRepo)
            {
                Console.Clear();
                Console.WriteLine("--- YENİ SEVKİYAT ATAMA ---");

                try
                {
                    Console.WriteLine("Görevlendirilecek Şoför ID: ");
                    int driverId = int.Parse(Console.ReadLine());

                    Console.Write("Varış noktası: ");
                    string dest = Console.ReadLine();

                    Console.Write("Yük ağırlığı (Ton): ");
                    decimal weight = decimal.Parse(Console.ReadLine());

                    var yeniShipment = new Shipment
                    {
                        DriverId = driverId,
                        Destination = dest,
                        Weight = weight,
                        Status = ShipmentStatus.Pending,
                    };

                    await logisticService.AssignShipmentAsync(yeniShipment, "E");

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nSevkiyat başarıyla oluşturuldu ve şoföre atandı!");
                }
                catch (LogisticsException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nİş KURALI HATASI: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nİş BEKLENMEDİK HATA: {ex.Message}");
                }
                finally
                {
                    Console.ResetColor();
                    Console.ReadLine();
                }
            }
        }
    }
}