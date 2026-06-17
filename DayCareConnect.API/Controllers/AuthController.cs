using DayCareConnect.API.Data;
using DayCareConnect.API.DTOs;
using DayCareConnect.API.Helpers;
using DayCareConnect.API.Models;
using Microsoft.AspNetCore.Mvc;


namespace DayCareConnect.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;


    public AuthController(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }
    
    [HttpPost("register-parent")]
    public IActionResult RegisterParent(RegisterParentDto dto)
    {
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = dto.Password,
            Role = "Parent"
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return Ok("Parent registered successfully");
    }
    
    
    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = _context.Users
            .FirstOrDefault(x =>
                x.Email == dto.Email &&
                x.PasswordHash == dto.Password);

        if (user == null)
        {
            return Unauthorized("Invalid credentials");
        }

        var token = JwtHelper.GenerateToken(
            user,
            _configuration);

        return Ok(new
        {
            token
        });
    }
}