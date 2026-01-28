using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace CrudApp.Extensions;

public static class CrudAppExtension
{
    private static int _nextId = ItemStore.Items.Count + 1;

    public static void UseCrudApp(this WebApplication app)
    {
        // GET all
        app.MapGet("/items", () => ItemStore.Items);

        // GET by ID
        app.MapGet("/items/{id:int}", (int id) =>
            ItemStore.Items.FirstOrDefault(i => i.Id == id) is Item item ? Results.Ok(item) : Results.NotFound()
        );
        //hello
        // POST - create
        app.MapPost("/items", async (HttpContext context) =>
        {
            var item = await context.Request.ReadFromJsonAsync<Item>();
            if (item == null || string.IsNullOrWhiteSpace(item.Name))
                return Results.BadRequest("Name required");

            item.Id = _nextId++;
            ItemStore.Items.Add(item);
            return Results.Created($"/items/{item.Id}", item);
        });

        // PUT - full update
        app.MapPut("/items/{id:int}", async (int id, HttpContext context) =>
        {
            var existing = ItemStore.Items.FirstOrDefault(i => i.Id == id);
            if (existing == null) return Results.NotFound();

            var updated = await context.Request.ReadFromJsonAsync<Item>();
            if (updated == null || string.IsNullOrWhiteSpace(updated.Name))
                return Results.BadRequest("Name required");

            existing.Name = updated.Name;
            return Results.Ok(existing);
        });

        // PATCH - partial update
        app.MapMethods("/items/{id:int}", new[] { "PATCH" }, async (int id, HttpContext context) =>
        {
            var existing = ItemStore.Items.FirstOrDefault(i => i.Id == id);
            if (existing == null) return Results.NotFound();

            var patchData = await context.Request.ReadFromJsonAsync<Item>();
            if (patchData == null) return Results.BadRequest("Invalid data");

            if (!string.IsNullOrWhiteSpace(patchData.Name))
                existing.Name = patchData.Name;

            return Results.Ok(existing);
        });

        // DELETE
        app.MapDelete("/items/{id:int}", (int id) =>
        {
            var item = ItemStore.Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return Results.NotFound();

            ItemStore.Items.Remove(item);
            return Results.NoContent();
        });
    }
}
