using FitLog.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace FitLog.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // İş kuralı hataları (doğrulama, yetki, bulunamadı) beklenen durumlardır; log'u kirletmesin
            if (ex is NotFoundException or Domain.Exceptions.ValidationException or DuplicateFollowException or UnauthorizedActionException)
                _logger.LogWarning("İstek reddedildi ({Type}): {Message} Path: {Path}", ex.GetType().Name, ex.Message, context.Request.Path);
            else
                _logger.LogError(ex, "Beklenmeyen bir hata oluştu. Path: {Path}", context.Request.Path);

            if (context.Response.HasStarted)
                throw;

            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, exception.Message),
            Domain.Exceptions.ValidationException => (HttpStatusCode.BadRequest, exception.Message),
            DuplicateFollowException => (HttpStatusCode.Conflict, exception.Message),
            UnauthorizedActionException => (HttpStatusCode.Forbidden, exception.Message),

            // Yeni eklenenler:
            ArgumentNullException => (HttpStatusCode.BadRequest, "Gerekli bir bilgi eksik."),
            ArgumentException => (HttpStatusCode.BadRequest, "Geçersiz bir değer girildi."),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Bu işlem için yetkiniz yok."),
            DbUpdateConcurrencyException => (HttpStatusCode.Conflict, "Bu kayıt başka bir işlem tarafından değiştirilmiş, lütfen tekrar deneyin."),
            DbUpdateException dbEx => (HttpStatusCode.BadRequest, ParseDbUpdateException(dbEx)),
            TaskCanceledException => (HttpStatusCode.RequestTimeout, "İstek zaman aşımına uğradı."),
            OperationCanceledException => (HttpStatusCode.RequestTimeout, "İşlem iptal edildi."),

            _ => (HttpStatusCode.InternalServerError, "Sunucu tarafında beklenmeyen bir hata oluştu.")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            success = false,
            message,
            errors = (exception as Domain.Exceptions.ValidationException)?.Errors,
            timestamp = DateTime.UtcNow
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

    private static string ParseDbUpdateException(DbUpdateException ex)
    {
        var innerMessage = ex.InnerException?.Message ?? ex.Message;

        // Yaygın SQL Server hata mesajlarını kullanıcı dostu hale getir
        if (innerMessage.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase) ||
        innerMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
        {
            return "Bu kayıt zaten mevcut (benzersiz bir alan tekrar edilmiş olabilir).";
        }

        if (innerMessage.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
        {
            return "İlişkili bir kayıt bulunamadığı için işlem tamamlanamadı.";
        }

        return "Veritabanı işlemi sırasında bir hata oluştu.";
    }
}
