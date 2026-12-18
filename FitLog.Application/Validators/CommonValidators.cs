using FitLog.Application.DTOs.Auth;
using FitLog.Application.DTOs.Comment;
using FitLog.Application.DTOs.Event;
using FitLog.Application.DTOs.Group;
using FitLog.Application.DTOs.Repost;
using FitLog.Application.DTOs.User;
using FitLog.Application.DTOs.Workout;
using FitLog.Application.DTOs.WorkoutTemplate;
using FluentValidation;

namespace FitLog.Application.Validators;

/// <summary>Frontend'deki şifre kuralının (validators.js) sunucu tarafı karşılığı.</summary>
public static class PasswordRuleExtensions
{
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .Must(value => !string.IsNullOrEmpty(value)
                           && value.Length >= 6 && value.Length <= 100
                           && value.Any(char.IsLower) && value.Any(char.IsUpper) && value.Any(char.IsDigit))
            .WithMessage("Şifre 6-100 karakter olmalı, büyük/küçük harf ve rakam içermeli.");
    }
}

public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
{
    public ForgotPasswordDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");
    }
}

public class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");
        RuleFor(x => x.Code).NotEmpty().Matches("^[0-9]{6}$").WithMessage("Kod 6 haneli olmalı.");
        RuleFor(x => x.NewPassword).StrongPassword();
    }
}

public class CreateCommentDtoValidator : AbstractValidator<CreateCommentDto>
{
    public CreateCommentDtoValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Yorum boş olamaz.")
            .MaximumLength(1000).WithMessage("Yorum en fazla 1000 karakter olabilir.");
    }
}

public class UpdateCommentDtoValidator : AbstractValidator<UpdateCommentDto>
{
    public UpdateCommentDtoValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Yorum boş olamaz.")
            .MaximumLength(1000).WithMessage("Yorum en fazla 1000 karakter olabilir.");
    }
}

public class CreateGroupDtoValidator : AbstractValidator<CreateGroupDto>
{
    public CreateGroupDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Grup adı boş olamaz.")
            .MaximumLength(100).WithMessage("Grup adı en fazla 100 karakter olabilir.");
        RuleFor(x => x.Description).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
    }
}

public class CreateEventDtoValidator : AbstractValidator<CreateEventDto>
{
    public CreateEventDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Etkinlik başlığı boş olamaz.")
            .MaximumLength(150).WithMessage("Başlık en fazla 150 karakter olabilir.");
        RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");
        RuleFor(x => x.Location).MaximumLength(250).WithMessage("Konum en fazla 250 karakter olabilir.");
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).When(x => x.Latitude.HasValue);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).When(x => x.Longitude.HasValue);
    }
}

public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
{
    public UpdateProfileDtoValidator()
    {
        RuleFor(x => x.Bio).MaximumLength(300).WithMessage("Biyografi en fazla 300 karakter olabilir.");
        RuleFor(x => x.City).MaximumLength(100).WithMessage("Şehir en fazla 100 karakter olabilir.");
    }
}

public class CompleteOnboardingDtoValidator : AbstractValidator<CompleteOnboardingDto>
{
    public CompleteOnboardingDtoValidator()
    {
        RuleForEach(x => x.PreferredWorkoutTypes).IsInEnum().WithMessage("Geçersiz antrenman türü.");
        RuleFor(x => x.FitnessGoal).MaximumLength(100);
        RuleFor(x => x.City).MaximumLength(100);
    }
}

public class CreateRepostDtoValidator : AbstractValidator<CreateRepostDto>
{
    public CreateRepostDtoValidator()
    {
        RuleFor(x => x.Note).MaximumLength(500).WithMessage("Not en fazla 500 karakter olabilir.");
    }
}

public class UpdateWorkoutDtoValidator : AbstractValidator<UpdateWorkoutDto>
{
    public UpdateWorkoutDtoValidator()
    {
        RuleFor(x => x.Description).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
        RuleFor(x => x.FocusArea).MaximumLength(50);
        RuleFor(x => x.CustomStat).MaximumLength(100);
        RuleFor(x => x.Distance).GreaterThan(0).When(x => x.Distance.HasValue).WithMessage("Mesafe pozitif bir değer olmalı.");
        RuleFor(x => x.Photo)
            .Must(f => f == null || (f.ContentType.StartsWith("image/") && f.Length <= 10 * 1024 * 1024))
            .WithMessage("Fotoğraf bir görsel olmalı ve en fazla 10MB olabilir.");
    }
}

public class CreateWorkoutTemplateDtoValidator : AbstractValidator<CreateWorkoutTemplateDto>
{
    public CreateWorkoutTemplateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Şablon adı boş olamaz.")
            .MaximumLength(100).WithMessage("Şablon adı en fazla 100 karakter olabilir.");
        RuleFor(x => x.Type).IsInEnum().WithMessage("Geçersiz antrenman türü.");
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.FocusArea).MaximumLength(50);
        RuleFor(x => x.CustomStat).MaximumLength(100);
    }
}
