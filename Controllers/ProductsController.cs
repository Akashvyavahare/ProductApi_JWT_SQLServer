using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi_JWT_SQLServer.Data;
using ProductApi_JWT_SQLServer.Models;
namespace ProductApi_JWT_SQLServer.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public class ProductsController(ProductDbContext db) : ControllerBase
{
 [HttpGet] public async Task<ActionResult<IEnumerable<Product>>> GetProducts()=>Ok(await db.Products.AsNoTracking().OrderByDescending(x=>x.Id).ToListAsync());
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id){var p=await db.Products.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id); return p is null?NotFound():Ok(p);}
 [HttpPost] public async Task<IActionResult> Create(Product p){p.Id=0;p.CreatedAt=DateTime.UtcNow;db.Products.Add(p);await db.SaveChangesAsync();return CreatedAtAction(nameof(Get),new{id=p.Id},p);}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,Product p){if(id!=p.Id)return BadRequest();var x=await db.Products.FindAsync(id);if(x is null)return NotFound();x.Name=p.Name;x.Description=p.Description;x.Price=p.Price;x.Quantity=p.Quantity;await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){var p=await db.Products.FindAsync(id);if(p is null)return NotFound();db.Products.Remove(p);await db.SaveChangesAsync();return NoContent();}
}
