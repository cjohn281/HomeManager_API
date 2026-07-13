using HomeManager_API.Data;
using Microsoft.EntityFrameworkCore;

namespace HomeManager_API.Areas.BudgetManager
{
    public static class BudgetManagerEndpoints
    {
        public static RouteGroupBuilder MapBudgetManagerEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/", async (AppDbContext db) =>
            {
                var persons = await db.tblPeople
                    .Select(ri => new { ri.prnID, ri.prnNameFirst, ri.prnEmail, ri.prnGUID })
                    .ToListAsync();

                return Results.Ok(persons);
            });

            return group;
        }
    }
}
