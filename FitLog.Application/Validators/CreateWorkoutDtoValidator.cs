using FluentValidation;
using FitLog.Application.DTOs.Workout;

namespace FitLog.Application.Validators
{
    public class CreateWorkoutDtoValidator : AbstractValidator<CreateWorkoutDto>
    {
        public CreateWorkoutDtoValidator() {

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Geçersiz antrenman türü.");


            RuleFor(x=>x.Description)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir");


            RuleFor(x => x.Distance)
                .GreaterThan(0).When(x => x.Distance.HasValue)
                .WithMessage("Mesafe pozitif bir değer olmalı.");


            RuleFor(x => x.Photo)
                .Must(BeAValidFileSize).When(x => x.Photo != null)
                .WithMessage("Dosya boyutu en fazla 10MB olabilir.");
                
            
        
        
        }
        private bool BeAValidFileSize(Microsoft.AspNetCore.Http.IFormFile? file)
        {
            if (file == null) return true;

            var isVideo = file.ContentType.StartsWith("video/");
            var maxSize = isVideo ? 100 * 1024 * 1024 :10 * 1024 * 1024;

            return file.Length <= maxSize;
        }


    }
}
