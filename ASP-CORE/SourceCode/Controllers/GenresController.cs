using CineShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CineShop.Controllers;
public class GenresController(ShopDb db):Controller{
 public async Task<IActionResult> Index()=>View(await db.Genres.ToListAsync());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Save(Genre g){if(!ModelState.IsValid)return View("Index",await db.Genres.ToListAsync());if(g.ID==0)db.Add(g);else {var old=await db.Genres.FindAsync(g.ID);if(old==null)return NotFound();old.Name=g.Name;}await db.SaveChangesAsync();return RedirectToAction("Index");}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var g=await db.Genres.FindAsync(id);if(g!=null&&!await db.Movies.AnyAsync(m=>m.GenreID==id)){db.Remove(g);await db.SaveChangesAsync();}return RedirectToAction("Index");}
}