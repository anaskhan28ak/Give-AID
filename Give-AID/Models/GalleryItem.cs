using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class GalleryItem
{
    public int GalleryItemId { get; set; }

    public string Caption { get; set; } = null!;

    public string? Tag { get; set; }

    public string? ImagePath { get; set; }

    public DateTime UploadedAt { get; set; }
}
