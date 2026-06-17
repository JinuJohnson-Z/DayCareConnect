using DayCareConnect.API.Data;
using DayCareConnect.API.DTOs;
using DayCareConnect.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace DayCareConnect.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChildController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ChildController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult CreateChild(CreateChildDto dto)
    {
        var child = new Child
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Allergies = dto.Allergies,
            MedicalNotes = dto.MedicalNotes,
            ParentId = dto.ParentId
        };

        _context.Children.Add(child);
        _context.SaveChanges();

        return Ok("Child created successfully");
    }

    [HttpGet]
    public IActionResult GetChildren()
    {
        return Ok(_context.Children.ToList());
    }
}