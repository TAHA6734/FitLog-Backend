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

            RuleFor(x => x.Photo)
                .Must(f => f!.ContentType.StartsWith("image/")).When(x => x.Photo != null)
                .WithMessage("Fotoğraf alanına sadece görsel dosyası yüklenebilir.");

            RuleFor(x => x.FocusArea).MaximumLength(50);
            RuleFor(x => x.CustomStat).MaximumLength(100);

            RuleFor(x => x.Tags)
                .Must(t => t == null || t.Count <= 10).WithMessage("En fazla 10 etiket eklenebilir.");
            RuleForEach(x => x.Tags)
                .NotEmpty().MaximumLength(30).WithMessage("Etiketler en fazla 30 karakter olabilir.");

            RuleFor(x => x.GpxFile)
                .Must(f => f!.Length <= 5 * 1024 * 1024).When(x => x.GpxFile != null)
                .WithMessage("GPX dosyası en fazla 5MB olabilir.");
                
            
        
        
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
