using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class VwDonationDetail
{
    public int DonationId { get; set; }

    public string ReceiptNo { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string DonorName { get; set; } = null!;

    public string NgoName { get; set; } = null!;

    public string CauseName { get; set; } = null!;
}
