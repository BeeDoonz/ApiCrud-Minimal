using Microsoft.EntityFrameworkCore;
using Person.Data;
using Person.Models;

namespace Person.Routes;

public static class PersonRoute
{
    public static void PersonRoutes(this WebApplication app)

    {
        var route = app.MapGroup("Person");
        route.MapPost("",
           async (PersonRequest req, PersonContext context) =>
            {
                var person = new PersonModel(req.name, req.idade); // Criamos uma instância que receberá as requesições 'name' e 'idade'.
                await context.AddAsync(person); // Adiciona essa pessoa dentro do banco de dados.
                await context.SaveChangesAsync(); // Commita no banco de dados
                
            });

        route.MapGet("", async (PersonContext context) =>
        {
            var people = await context.People.ToListAsync();
            if (people.Count == 0) 
            
                return Results.NoContent(); 
            

            return Results.Ok(people); // O people é para retonar a lista de pessoas.
            // Aqui fiz uma verificação dos dados. Se a lista estiver vazia, irá retornar 404 , se não, 204.
        });

        route.MapPut("{id:guid}",
           async (Guid id, PersonRequest req, PersonContext context) =>
           {
               var person =
                   await context.People.FirstOrDefaultAsync(x => x.Id == id); // Ou o FindAsync(id);

               if (person == null)
               
                   return Results.NotFound();
               
               person.ChanceName(req.name, req.idade);
               await context.SaveChangesAsync();

               return Results.Ok(person);
           });

        route.MapDelete("{id:guid}", async (Guid id, PersonContext context) =>
        {
            var person = await context.People.FirstOrDefaultAsync(x => x.Id == id); // Ou o FindAsync(id);
            
            if (person == null)
               
                return Results.NotFound();
            
            person.SoftDeletePerson();
            await context.SaveChangesAsync();
            return Results.Ok("Usuário desativado.");
        });
        // Existe Hard Delete (Excluido do DB) e Soft Delete (mantém histórico)
    }

}
