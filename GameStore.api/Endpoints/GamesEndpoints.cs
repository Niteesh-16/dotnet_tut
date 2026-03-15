
using GameStore.api.Dtos;

namespace GameStore.api.Endpoints;

public static class GamesEndpoints
{
    private static List<GameDto> games =
[
   new GameDto(1, "The Legend of Zelda: Breath of the Wild", "Action-Adventure", 59.99m, new DateOnly(2017, 3, 3)),
    new GameDto(2, "God of War", "Action-Adventure", 49.99m, new DateOnly(2018, 4, 20)),
    new GameDto(3, "Red Dead Redemption 2", "Action-Adventure", 59.99m, new DateOnly(2018, 10, 26)),
    new GameDto(4, "The Witcher 3: Wild Hunt", "RPG", 39.99m, new DateOnly(2015, 5, 19)),
    new GameDto(5, "Minecraft", "Sandbox", 26.95m, new DateOnly(2011, 11, 18))
];


    public static void MapGamesEndpoints(this WebApplication app)
    {
        
        var group = app.MapGroup("/games");
        //GET /games
        group.MapGet("/", () =>
        {
            foreach (var game in games) // this will loop through each game in the list and print its details to the console (terminal) for debugging purposes
            {
                Console.WriteLine($"Id: {game.Id}, Name: {game.Name}, Genre: {game.Genre}, Price: {game.Price}, Release Date: {game.ReleaseDate}");
            }
            ;
            return games;
        });

        //GET /games/{id}
        group.MapGet("/{id}", (int id) =>
        {

            var GObj = games.Find(g => g.Id == id);

            if (GObj == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(GObj);
        }).WithName("GetGameById"); // this is used to give a name to the route, which can be used later to generate URLs for this specific route.

        //POST /games
        group.MapPost("/", (CreateGameDto game) =>
        {


            GameDto G = new GameDto(games.Count + 1, game.Name, game.Genre, game.Price, game.ReleaseDate);

            games.Add(G);
            // return Results.Created($"/games/{G.Id}", G); //this will return a 201 Created response with the location of the newly created game 
            // and the game data in the response body
            return Results.CreatedAtRoute("GetGameById", new { id = G.Id }, G);

        });


        // PUT//games/1
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            int index = games.FindIndex(g => g.Id == id);


            if (index == -1)
            {
                return Results.NotFound();
            }


            games[index] = new GameDto(id, updatedGame.Name, updatedGame.Genre, updatedGame.Price, updatedGame.ReleaseDate);


            return Results.NoContent();
        });


        //Delete /games/{id}
        group.MapDelete("/{id}", (int id) =>
        {
            // int index = games.FindIndex(g => g.Id == id); // finding the index of the game with the specified id in the list of games using the FindIndex method.
            // if (index == -1)
            // {
            //     return Results.NotFound();
            // }
            // games.RemoveAt(index);

            if (games.Find(g => g.Id == id) == null) // if the element is not found with the id it will return null,
                                                     //similary how if index of an element cant be found it return -1
            {
                return Results.NotFound();
            }

            games.RemoveAll(g => g.Id == id);// using RemoveAll method to remove all games that match the specified id. 
                                             // As we can give a condition to the RemoveAll method, it will remove all games that satisfy the condition (g.Id == id) from the list.
                                             //Remove method removes the first occurence but cant take a condition as parameter, so we cant use it here as we need to remove the game with the specified id.
            return Results.NoContent();
        });
    }
}
