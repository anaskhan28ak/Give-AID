using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Donation
{
    public int DonationId { get; set; }

    public string ReceiptNo { get; set; } = null!;

    public int? UserId { get; set; }

    public int NgoId { get; set; }

    public int CauseId { get; set; }

    public decimal Amount { get; set; }

    public string Frequency { get; set; } = null!;

    public string PaymentMethod { get; set; } = null!;

    public string Status { get; set; } = null!;

    public bool IsAnonymous { get; set; }

    public string DonorName { get; set; } = null!;

    public string DonorEmail { get; set; } = null!;

    public string? DonorPhone { get; set; }

    public string? DonorCity { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Cause Cause { get; set; } = null!;

    public virtual Ngo Ngo { get; set; } = null!;

    public virtual User? User { get; set; }
}
