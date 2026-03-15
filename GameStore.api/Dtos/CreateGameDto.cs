using System.ComponentModel.DataAnnotations;

namespace GameStore.api.Dtos;

public record CreateGameDto

(
   [Required] [StringLength(50)] string Name, // this is used to specify that the Name property is required and cannot be null or empty when creating a new game. If the client tries to create a game without providing a name, the validation will fail and an error response will be returned.
   //Required adn StringLength ()is a data annotation attribute that is used to specify that a property is required and cannot be null or empty and lenght shld be less than of 50 char.
   //  It is part of the System.ComponentModel.DataAnnotations namespace and can be applied to properties in a class to enforce validation rules when creating or updating objects.
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);