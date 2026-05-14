using LogiTrack.Core.Entities;
using LogiTrack.Data.Repositories;
using LogiTrack.Core.Exceptions;
using LogiTrack.Business.Services;
using LogiTrack.Core.Enums;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.CompilerServices;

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
            Console.WriteLine("3. Sevkiyatları Getir");
            Console.WriteLine("4. Sevkiyatları Detaylı Getir");


            var tercih = Console.ReadLine();

            switch (tercih) { 
                
                case "1":
                    await SoforEkleUI(driverService);
                    break;
                case "2":
                    await SevkiyatEkleUI(service, driverRepo);
                    break;
                case "3":
                    await SevkiyatlariGetir(repo);
                    break;
                case "4":
                    await SevkiyatlariDetayliGetirUI(service);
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
            async Task SevkiyatlariGetir(ShipmentRepository repo)
            {
                Console.Clear();
                Console.WriteLine("--- TÜM SEVKİYATLAR ---");

                // 1. Veriyi repo üzerinden çek ve bir listeye koy
                var shipments = await repo.GetAllShipmentsAsync();

                // 2. Liste boş mu kontrol et
                if (shipments == null || !shipments.Any())
                {
                    Console.WriteLine("Henüz kayıtlı bir sevkiyat bulunamadı.");
                }
                else
                {
                    // 3. Her bir sevkiyatı ekrana yazdır
                    foreach (var s in shipments)
                    {
                        Console.WriteLine($"ID: {s.Id} | Hedef: {s.Destination} | Ağırlık: {s.Weight}t | Durum: {s.Status}");
                    }
                }

                Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                Console.ReadKey();
            }

            async Task SevkiyatlariDetayliGetirUI(LogisticsService service)
            {
                Console.Clear();
                Console.WriteLine("==========================================================================");
                Console.WriteLine("                      DETAYLI SEVKİYAT VE ŞOFÖR LİSTESİ                   ");
                Console.WriteLine("==========================================================================");
                Console.WriteLine(string.Format("{0,-5} | {1,-15} | {2,-15} | {3,-10} | {4,-10}", "ID", "ŞOFÖR", "VARIIŞ", "AĞIRLIK", "DURUM"));
                Console.WriteLine("--------------------------------------------------------------------------");

                var list = await service.GetDetailedShipmentListAsync();

                if (!list.Any())
                {
                    Console.WriteLine("Sistemde henüz bir sevkiyat kaydı bulunamadı.");
                }
                else
                {
                    foreach (var s in list)
                    {
                        // s.Driver.FirstName sayesinde ilişkisel veriye ulaşıyoruz!
                        string driverName = s.Driver != null ? $"{s.Driver.FirstName} {s.Driver.LastName}" : "Şoför Atanmamış";

                        Console.WriteLine(string.Format("{0,-5} | {1,-15} | {2,-15} | {3,-10} | {4,-10}",
                            s.Id,
                            driverName,
                            s.Destination,
                            s.Weight + "t",
                            s.Status));
                    }
                }

                Console.WriteLine("==========================================================================");
                Console.WriteLine("\nAna menüye dönmek için bir tuşa basın...");
                Console.ReadKey();
            }

        }
    }
}