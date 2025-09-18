using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Domain;

namespace API.Controllers;

public class ActivitiesController(AppDbContext context) : BaseApiController
{
  [HttpGet]
  public async Task<ActionResult<List<Activity>>> GetActivities() => await context.Activities.ToListAsync();
  
  [HttpGet("{id}")]
  public async Task<ActionResult<Activity>> GetActivityDetial(string id)
  {
    var activity = await context.Activities.FindAsync(id);

    return activity != null ? activity : NotFound();
  }  
}