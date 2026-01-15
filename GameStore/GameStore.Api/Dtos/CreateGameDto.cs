using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

// DTO: 서버와 클라이언트 간 데이터가 어떻게 전송되고 사용되는지에 대한 공유된 구조체이다. 
public record CreateGameDto(
    [Required][StringLength(50)] string Title,
    [Required]string Genre,
    [Range(1,100)]decimal Price,
    [Required]DateOnly ReleaseDate
);