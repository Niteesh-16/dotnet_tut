using GameStore.api.Data;
using GameStore.api.Dtos;
using GameStore.api.Endpoints;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation(); // this is used to add validation services to the application, which will allow us to validate the incoming data for our endpoints using data annotations defined in our DTOs (Data Transfer Objects).

var connString= "DataSource= GameStore.db";

builder.Services.AddSqlite<GameStoreContext>(connString); // this is used to add the GameStoreContext as a service to the application, which will allow us to use it for database operations. The connection string is passed as a parameter to specify the database file to be used (GameStore.db in this case).   

var app = builder.Build(); // this is used to listen to incoming HTTP requests and send responses back to the client


app.MapGamesEndpoints(); // this will call the MapGamesEndpoints method defined in the GamesEndpoints class, which will map all the endpoints related to games to the app.
// the above is will rewritten by complier as GamesEndpoints.MapGamesEndpoints(app); // this will call the MapGamesEndpoints method defined in the GamesEndpoints class, which will map all the endpoints related to games to the app.

app.MigrateDb(); // this will call the MigrateDb method defined in the DataExtensions class, which will apply any pending migrations to the database. This ensures that the database schema is up to date with the latest changes defined in the code.


app.Run(); 

