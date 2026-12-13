using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class PresetAmount
{
    public int PresetAmountId { get; set; }

    public decimal Amount { get; set; }

    public string? Label { get; set; }

    public bool IsDefault { get; set; }
}
