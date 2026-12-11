using System.ComponentModel.DataAnnotations;

namespace SmartQueue.Application.DTOs;

public record EnqueueRequestDto(
    [Required(ErrorMessage = "Müştəri adı mütləqdir.")]
    [MinLength(2, ErrorMessage = "Ad ən azı 2 simvoldan ibarət olmalıdır.")]
    [MaxLength(100, ErrorMessage = "Ad 100 simvoldan çox ola bilməz.")]
    string Name
);



