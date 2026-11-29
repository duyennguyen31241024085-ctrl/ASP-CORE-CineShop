using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace CineShop.Models;
public class Genre {
 public int ID {get;set;}
 [Required,StringLength(200)] public string Name {get;set;}
}
public class Movie {
 public int ID {get;set;}
 [Required,StringLength(200,MinimumLength=3)] public string Title {get;set;}
 public string Summary {get;set;}
 [DataType(DataType.Date)] public DateTime ReleaseDate {get;set;}
 [Range(1,int.MaxValue)] public int GenreID {get;set;}
 public Genre GenreObj {get;set;}
 [Range(5000,100000000),Column(TypeName="decimal(18,2)")] public decimal Price {get;set;}
 [Range(1,5)] public double Rated {get;set;}
 public string PicturePath {get;set;}
 [NotMapped] public IFormFile PictureUpload {get;set;}
}
public class MovieReview {
 public int ID {get;set;}
 public int MovieID {get;set;}
 public Movie Movie {get;set;}
 [Required,StringLength(450)] public string UserId {get;set;}
 [Range(1,5)] public int Stars {get;set;}
 [StringLength(1000)] public string Comment {get;set;}
 public DateTime CreatedAt {get;set;}
}
public class HoaDon {
 [Key] public int MaHoaDon {get;set;}
 public List<ChiTietHoaDon> ChiTietHoaDons {get;set;}=new();
 [Column(TypeName="decimal(18,2)")] public decimal TongTien {get;set;}
 public DateTime NgayLap {get;set;}
 public ShippingDetail Shipping {get;set;}
}
public class ChiTietHoaDon {
 [Key] public int MaChiTietHoaDon {get;set;}
 public int MaHoaDon {get;set;}
 [ForeignKey(nameof(MaMovie))] public Movie MovieObj {get;set;}
 public int MaMovie {get;set;}
 public int SoLuong {get;set;}
}
public class ShippingDetail {
 public int ID {get;set;}
 [Required] public string Name {get;set;}
 [Required] public string Address {get;set;}
 [Required,EmailAddress] public string Email {get;set;}
 [Required,Phone] public string Mobile {get;set;}
}
public class ShopDb(DbContextOptions<ShopDb> options):IdentityDbContext(options){
 public DbSet<MovieReview> MovieReviews=>Set<MovieReview>();
 public DbSet<Movie> Movies=>Set<Movie>();
 public DbSet<Genre> Genres=>Set<Genre>();
 public DbSet<HoaDon> HoaDons=>Set<HoaDon>();
 public DbSet<ChiTietHoaDon> ChiTietHoaDons=>Set<ChiTietHoaDon>();
 public DbSet<ShippingDetail> ShippingDetails=>Set<ShippingDetail>();
 protected override void OnModelCreating(ModelBuilder b){
 base.OnModelCreating(b);
 b.Entity<MovieReview>().HasIndex(x=>new{x.MovieID,x.UserId}).IsUnique();
 b.Entity<Movie>().HasOne(m=>m.GenreObj).WithMany().HasForeignKey(m=>m.GenreID);
 b.Entity<Genre>().HasData(new Genre{ID=1,Name="Khoa học viễn tưởng"},new Genre{ID=2,Name="Phiêu lưu"},new Genre{ID=3,Name="Hoạt hình"});
 b.Entity<Movie>().HasData(Enumerable.Range(1,5).Select(i=>new Movie{ID=i,Title=new[]{"Hành tinh ánh sáng","Đại dương bí ẩn","Thành phố mây","Chuyến tàu sao","Khu rừng kỳ diệu"}[i-1],Summary="Câu chuyện điện ảnh giả tưởng",ReleaseDate=new DateTime(2027,12,i),GenreID=(i-1)%3+1,Price=50000+i*10000,Rated=4,PicturePath="/images/no-image.svg"}).ToArray());
 }
}