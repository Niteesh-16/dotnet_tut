using GameStore.api.Dtos;
using GameStore.api.Endpoints;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation(); // this is used to add validation services to the application, which will allow us to validate the incoming data for our endpoints using data annotations defined in our DTOs (Data Transfer Objects).

var app = builder.Build(); // this is used to listen to incoming HTTP requests and send responses back to the client


app.MapGamesEndpoints(); // this will call the MapGamesEndpoints method defined in the GamesEndpoints class, which will map all the endpoints related to games to the app.
// the above is will rewritten by complier as GamesEndpoints.MapGamesEndpoints(app); // this will call the MapGamesEndpoints method defined in the GamesEndpoints class, which will map all the endpoints related to games to the app.
app.Run(); 