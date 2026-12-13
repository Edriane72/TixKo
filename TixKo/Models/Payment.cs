namespace TixKo.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public decimal AmountPaid { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public string? ProofOfPayment { get; set; }
    public DateTime PaidAt { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    public int? VerifiedById { get; set; }
    public Organizer? VerifiedBy { get; set; }
    public DateTime? VerifiedAt { get; set; }
}