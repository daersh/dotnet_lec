using GameStore.Api.Dtos;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    private static List<GameDto> games = [
        new(1, "The Legend of Zelda: Breath of the Wild", "Action-adventure", 59.99m, new DateOnly(2017, 3, 3)),
        new(2, "God of War", "Action-adventure", 39.99m, new DateOnly(2018, 4, 20)),
        new(3, "Red Dead Redemption 2", "Action-adventure", 59.99m, new DateOnly(2018, 10, 26)),
        new(4, "Minecraft", "Sandbox", 26.95m, new DateOnly(2011, 11, 18)),
        new(5, "The Witcher 3: Wild Hunt", "Action RPG", 49.99m, new DateOnly(2015, 5, 19))
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        // GET /games 
        group.MapGet("/", () => GetGames());

        // GET /games/1
        group.MapGet("/{id}", (int id) => GetGame(id)).WithName("GetGame");
        
        // POST /games
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            var game = new GameDto(
                games.Max(g => g.Id) + 1,
                newGame.Title,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate
            );
            games.Add(game);
            return Results.CreatedAtRoute("GetGame", new { id = game.Id }, game);
        });

        // PUT /games/1
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            
            var index = games.FindIndex(g => g.Id == id);
            
            if(index == -1) return Results.NotFound();

            games[index] = new GameDto(
                id,
                updatedGame.Title,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        // DELETE /games/{id}
        group.MapDelete("/{id}", (int id) =>
        {
            var index = games.FindIndex(g => g.Id == id);
            games.RemoveAll(game => game.Id == id);
            return Results.NoContent();
        });
    }

    public static IResult GetGames()=> games is not null ? Results.Ok(games) : Results.NotFound();

    public static IResult GetGame(int id){
        var game = games.FirstOrDefault(g => g.Id == id);
        return game is not null ? Results.Ok(game) : Results.NotFound();
    }

}