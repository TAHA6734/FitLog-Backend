namespace FitLog.Application.DTOs.Payment;

public class InitiatePremiumPaymentDto
{
    public string CardHolderName { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public string ExpireMonth { get; set; } = string.Empty;
    public string ExpireYear { get; set; } = string.Empty;
    public string Cvc { get; set; } = string.Empty;
}

public class PremiumPaymentResultDto
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public DateTime? PremiumExpiresAt { get; set; }
}






