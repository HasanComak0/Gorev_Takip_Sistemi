using Gorev_Takip_Sistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace Gorev_Takip_Sistemi.Data
{
    public class ApplicationDbContext : DbContext//DbContext veritabanıyla iletişim kurduğu için ve hazır methodları olduğu için kullanılıyor
    {
        public DbSet<TodoItem> TodoItems { get; set; }//bu DbSet varya direkt tablo TodoItem mesela sadece tek bi satırı oluşturuyo tek bi nesne DbSette o nesnelerin hepsini tutan tablo

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)//DbContextOptions yazdığımız DbContext için belirli ayarları alıyo hangi veritabanı vs.
            : base(options)//options parametresini kalıtım aldığım üst sınıfa gönder yani DbContexte.//"Ey DbContext, sana gerekli ayarları (options) veriyorum. Bunları kullanarak çalış."
        {
            
        }
    }
}
