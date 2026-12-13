using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Event
{
    public int EventId { get; set; }

    public int NgoId { get; set; }

    public string Title { get; set; } = null!;

    public DateOnly EventDate { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public string? Venue { get; set; }

    public string City { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public string? ImagePath { get; set; }

    public virtual ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

    public virtual Ngo Ngo { get; set; } = null!;
}
