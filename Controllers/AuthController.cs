using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi_JWT_SQLServer.Data;
using ProductApi_JWT_SQLServer.DTOs;
using ProductApi_JWT_SQLServer.Models;
using ProductApi_JWT_SQLServer.Services;
namespace ProductApi_JWT_SQLServer.Controllers;
[ApiController, Route("api/[controller]")]
public class AuthController(ProductDbContext db, JwtService jwt) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (await db.Users.AnyAsync(x=>x.Username==request.Username)) return Conflict(new {message="Username already exists."});
        var user=new User { Username=request.Username, PasswordHash=new PasswordHasher<User>().HashPassword(null!,request.Password) };
        db.Users.Add(user); await db.SaveChangesAsync(); return Ok(new {message="User registered successfully."});
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user=await db.Users.SingleOrDefaultAsync(x=>x.Username==request.Username);
        if(user is null || new PasswordHasher<User>().VerifyHashedPassword(user,user.PasswordHash,request.Password)==PasswordVerificationResult.Failed) return Unauthorized(new {message="Invalid username or password."});
        return Ok(new {token=jwt.CreateToken(user),tokenType="Bearer",expiresInMinutes=60});
    }
}
