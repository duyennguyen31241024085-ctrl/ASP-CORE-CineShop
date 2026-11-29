using CineShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
namespace CineShop.Controllers;
public class MoviesController(ShopDb db,IWebHostEnvironment env,IConfiguration config):Controller {
 Dictionary<int,int> Cart()=>JsonSerializer.Deserialize<Dictionary<int,int>>(HttpContext.Session.GetString("cart")??"{}");
 void Save(Dictionary<int,int> c)=>HttpContext.Session.SetString("cart",JsonSerializer.Serialize(c));
 public async Task<IActionResult> Index(string q="",int genre=0,string sort=""){var movies=db.Movies.Include(x=>x.GenreObj).AsQueryable();if(!string.IsNullOrWhiteSpace(q))movies=movies.Where(x=>x.Title.Contains(q));if(genre>0)movies=movies.Where(x=>x.GenreID==genre);movies=sort=="price"?movies.OrderBy(x=>x.Price):sort=="rating"?movies.OrderByDescending(x=>x.Rated):movies.OrderBy(x=>x.ID);Genres(genre);ViewBag.ReviewScores=await db.MovieReviews.GroupBy(x=>x.MovieID).Select(g=>new{Id=g.Key,Score=g.Average(x=>x.Stars)}).ToDictionaryAsync(x=>x.Id,x=>x.Score);ViewBag.Query=q;ViewBag.Sort=sort;return View(await movies.ToListAsync());}
 public async Task<IActionResult> Details(int id){var m=await db.Movies.Include(x=>x.GenreObj).FirstOrDefaultAsync(x=>x.ID==id);if(m==null)return NotFound();ViewBag.IsFavorite=Favorites().Contains(id);ViewBag.Reviews=await db.MovieReviews.Where(x=>x.MovieID==id).OrderByDescending(x=>x.CreatedAt).ToListAsync();return View(m);}
 [Microsoft.AspNetCore.Authorization.Authorize,HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult> Review(int id,int stars,string comment){
 if(stars<1||stars>5||(comment?.Length??0)>1000)return BadRequest("Invalid review");
 if(!await db.Movies.AnyAsync(x=>x.ID==id))return NotFound();
 var uid=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
 if(string.IsNullOrEmpty(uid))return Challenge();
 var review=await db.MovieReviews.FirstOrDefaultAsync(x=>x.MovieID==id&&x.UserId==uid);
 if(review==null){review=new MovieReview{MovieID=id,UserId=uid};db.MovieReviews.Add(review);}
 review.Stars=stars;review.Comment=comment;review.CreatedAt=DateTime.UtcNow;
 await db.SaveChangesAsync();return RedirectToAction(nameof(Details),new{id});}

 List<int> Favorites()=>JsonSerializer.Deserialize<List<int>>(HttpContext.Session.GetString("favorites")??"[]")??new();
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ToggleFavorite(int id){var ids=Favorites();if(ids.Contains(id))ids.Remove(id);else if(await db.Movies.AnyAsync(x=>x.ID==id))ids.Add(id);HttpContext.Session.SetString("favorites",JsonSerializer.Serialize(ids));return RedirectToAction(nameof(Details),new{id});}
 public async Task<IActionResult> Wishlist(){var ids=Favorites();return View(await db.Movies.Include(x=>x.GenreObj).Where(x=>ids.Contains(x.ID)).ToListAsync());}
 void Genres(int id=0)=>ViewBag.Genres=new SelectList(db.Genres,"ID","Name",id);
 public IActionResult Create(){Genres();return View("Form",new Movie{ReleaseDate=DateTime.Today.AddDays(1),Rated=4});}
 public async Task<IActionResult> Edit(int id){var m=await db.Movies.FindAsync(id);if(m==null)return NotFound();Genres(m.GenreID);return View("Form",m);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> SaveMovie(Movie m){
 if(m.ReleaseDate.Date<DateTime.Today)ModelState.AddModelError("ReleaseDate","Ngày phát hành không được ở quá khứ");
 if(!await db.Genres.AnyAsync(g=>g.ID==m.GenreID))ModelState.AddModelError("GenreID","Thể loại không hợp lệ");
 var old=m.ID==0?null:await db.Movies.FindAsync(m.ID);
 if(m.ID!=0&&old==null)return NotFound();
 if(m.PictureUpload!=null){var ext=Path.GetExtension(m.PictureUpload.FileName).ToLowerInvariant();if(!new[]{".jpg",".jpeg",".png",".webp",".gif"}.Contains(ext)||m.PictureUpload.Length>5000000)ModelState.AddModelError("PictureUpload","Ảnh không hợp lệ hoặc vượt 5 MB");}
 if(!ModelState.IsValid){Genres(m.GenreID);return View("Form",m);}
 m.PicturePath=old?.PicturePath??"/images/no-image.svg";
 if(m.PictureUpload!=null){var folder=Path.Combine(env.WebRootPath,"images","uploads");Directory.CreateDirectory(folder);var name=Guid.NewGuid().ToString("N")+Path.GetExtension(m.PictureUpload.FileName).ToLowerInvariant();using var stream=System.IO.File.Create(Path.Combine(folder,name));await m.PictureUpload.CopyToAsync(stream);m.PicturePath="/images/uploads/"+name;}
 if(old==null)db.Movies.Add(m);else db.Entry(old).CurrentValues.SetValues(m);
 await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var m=await db.Movies.FindAsync(id);if(m!=null&&!await db.ChiTietHoaDons.AnyAsync(x=>x.MaMovie==id)){db.Remove(m);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> AddToCart(int id){var c=Cart();if(await db.Movies.AnyAsync(x=>x.ID==id))c[id]=Math.Min(99,c.GetValueOrDefault(id)+1);Save(c);return RedirectToAction("CartPage");}
 [HttpPost,ValidateAntiForgeryToken] public IActionResult UpdateCart(int id,int quantity){var c=Cart();if(c.ContainsKey(id)){if(quantity<=0)c.Remove(id);else c[id]=Math.Min(quantity,99);}Save(c);return RedirectToAction("CartPage");}
 async Task<HoaDon> Order(){var c=Cart();var movies=await db.Movies.Where(x=>c.Keys.Contains(x.ID)).ToListAsync();var o=new HoaDon{NgayLap=DateTime.Now};foreach(var m in movies)o.ChiTietHoaDons.Add(new(){MaMovie=m.ID,MovieObj=m,SoLuong=c[m.ID]});o.TongTien=o.ChiTietHoaDons.Sum(x=>x.SoLuong*x.MovieObj.Price);return o;}
 public async Task<IActionResult> CartPage()=>View(await Order());
 public IActionResult Checkout()=>View(new ShippingDetail());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Checkout(ShippingDetail detail){var o=await Order();if(o.ChiTietHoaDons.Count==0)ModelState.AddModelError("","Giỏ hàng trống");if(!ModelState.IsValid)return View(detail);o.Shipping=detail;db.HoaDons.Add(o);await db.SaveChangesAsync();HttpContext.Session.Remove("cart");var gmail=config["Email:Address"];var password=config["Email:AppPassword"];if(!string.IsNullOrWhiteSpace(gmail)&&!string.IsNullOrWhiteSpace(password)){try{using var smtp=new System.Net.Mail.SmtpClient("smtp.gmail.com",587){EnableSsl=true,Credentials=new System.Net.NetworkCredential(gmail,password)};using var msg=new System.Net.Mail.MailMessage(gmail,detail.Email,"CineShop - Xac nhan don hang",$"Don {o.MaHoaDon}: {o.TongTien:N0} VND");await smtp.SendMailAsync(msg);}catch(Exception e){Console.WriteLine(e.Message);}}return View("Completed",o);}
}