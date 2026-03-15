

namespace GameStore.api.Models;

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }


    public  Genre ?Genre { get; set; } // this is used to specify the genre of the game, 
    // which is a reference to the Genre class defined above. 
    // This allows us to associate a game with a specific genre and access the genre's properties when needed.


    public int GenreId { get; set; } // this is used to store the foreign key reference to the Genre class. 
     // It allows us to link a game to a specific genre by storing the genre's unique

    public decimal Price { get; set; }

    public DateTime ReleaseDate { get; set; }


}
