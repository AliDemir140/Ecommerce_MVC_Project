# NTier-ECommerce Project

.Net Core altyapýsýna ait ve .Net 7 ile birlikte geliþtirilmiþ Ntier katmanlý mimari dahilinde kullanýma sunulan bir e ticaret projesidir. Projede kullanýlan katmanlar aþaðýdaki gibidir;

## Müþteri Ýsteði
 
  Global alanda B2B satýþ gerçekleþtirilen bir þirkete sahibiz. Þirket bünyesinde ürünler, çalýþanlar, müþteriler, sipariþ gibi tablolara ihtiyacýmýz olacaktýr. Bu tablolara daha sonra uygulanacak iþlemleri sizlere ayrýntýlý olarak aktaracaðýz. Fakat ilk etap projemizin geliþime açýk ve sürdürebilinir olmasý için temiz bir altyapýya sahip olmasý gerekmektedir. Altyapýyý oluþturup test iþlemleri tamamlandýktan sonra isteklerimize devam edeceðiz.


## DAL (Data Access Layer): Veriye ulaþým katmaný,

Kütüphaneler: 
	- Microsoft.EntityFrameworkCore.SqlServer -v 7.0.20
	- Microsoft.EntityFrameworkCore.Tools -v 7.0.20
	- Microsoft.AspNetCore.Identity.EntityFrameworkCore -v 7.0.20
	- Bogus

- Entity
	- Category + Console'da test yapýldý.
	- Product
	- Supplier
	- Customer
	- Employee
	- Order
	- Order Detail
- Enums
- Context (veritabaný tablo testi)
- Repositories 
	- Abstracts
		- IRepository (amacý bütün entitylere ortak eylemleri aktarmak)
	- Concretes
		- BaseRepository (amacý IRepository'den iþlemlerin kurallarý dahilinde metotlarý doldurmak)
- Abstracts
- Concrets
- Seeds (Fake datalarý barýndýran klasör.)


## Veritabaný baðlantý iþlemi
Veritabaný baðlantý iþlemi için appsettings.json içerisinde bulunan `LocalConnection` anahtarýna baðlantý deðerinizi eklemeniz gerekmektedir. örn. `"LocalConnection": "server=DESKTOP-J4PTH70;database=Yzl3447_ProjectDB;uid=sa;pwd=123;TrustServerCertificate=True;",`