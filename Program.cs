using Gorev_Takip_Sistemi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);//Buradaki builder uygulamanın kurulumunu yapan nesne.

//builder.Services = ASP.NET'in servis kayıt alanıdır.
//Uygulama boyunca kullanılacak servisleri buraya kaydederiz.
//Controller veya başka bir sınıf ihtiyaç duyduğunda DI Container buradan oluşturur.

//builder.Configuration = Bu direk uygulamanın ayarlar dosyasında yani AppSettings.json dosyasından verileri okumamız iççin var
//AddDbContext = AddDbContext<ApplicationDbContext>() mesela diyo ki "Servis Kutusuna ApplicationDbContext'i ekle" yani artık uygulamanın herhangi bir yerinde ApplicationDbContext isteyebiliriz
//GetConnectionString("DefaultConnection") = "appsettings.json dosyasındaki DefaultConnection isimli Connection String'i getir."
builder.Services.AddDbContext<ApplicationDbContext>(options => //bu lambdayı açıyoz çünkü ApplicationDbContext'in ayarlarını options içinde yapıcam diyoruz
{//Burada ApplicationDbContext'i DI Container'a kayıt ediyoruz.
 //Dependency Injection ise biri constructor'da ApplicationDbContext istediği zaman gerçekleşiyor.

    options.UseSqlServer(//"Veritabanı olarak SQL Server kullan."
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todo}/{action=Index}/{id?}");//bu satır diyo ki kullanıcı url kısmına hiçbişey yazmazsa yani https://localhost:7135/
                                                       //olursa default olarak https://localhost:7135/home adresine gitsin

app.Run();
