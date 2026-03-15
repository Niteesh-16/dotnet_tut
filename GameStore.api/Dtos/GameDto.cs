namespace GameStore.api.Dtos;
//A DTO (Data Transfer Object) is an object used to transfer data between different layers of an application while controlling what data is sent or received.
// It acts as a data contract between the API and the client.
public record GameDto
(

    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
