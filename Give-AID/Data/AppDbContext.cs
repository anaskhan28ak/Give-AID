using System;
using System.Collections.Generic;
using Give_AID.Models;
using Microsoft.EntityFrameworkCore;

namespace Give_AID.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AboutPage> AboutPages { get; set; }

    public virtual DbSet<Campaign> Campaigns { get; set; }

    public virtual DbSet<Cause> Causes { get; set; }

    public virtual DbSet<ContactMessage> ContactMessages { get; set; }

    public virtual DbSet<Donation> Donations { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<EventRegistration> EventRegistrations { get; set; }

    public virtual DbSet<Faq> Faqs { get; set; }

    public virtual DbSet<GalleryItem> GalleryItems { get; set; }

    public virtual DbSet<Invitation> Invitations { get; set; }

    public virtual DbSet<Ngo> Ngos { get; set; }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<PresetAmount> PresetAmounts { get; set; }

    public virtual DbSet<Programme> Programmes { get; set; }

    public virtual DbSet<ProgrammeInterest> ProgrammeInterests { get; set; }

    public virtual DbSet<Query> Queries { get; set; }

    public virtual DbSet<QueryReply> QueryReplies { get; set; }

    public virtual DbSet<SiteSetting> SiteSettings { get; set; }

    public virtual DbSet<TeamMember> TeamMembers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VwDonationDetail> VwDonationDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AboutPage>(entity =>
        {
            entity.HasKey(e => e.AboutPageId).HasName("PK__AboutPag__C5AD314E7E094917");

            entity.HasIndex(e => e.Slug, "UQ__AboutPag__BC7B5FB656E0AA83").IsUnique();

            entity.Property(e => e.Paragraph1).HasMaxLength(1000);
            entity.Property(e => e.Paragraph2).HasMaxLength(1000);
            entity.Property(e => e.Slug).HasMaxLength(60);
            entity.Property(e => e.Subtitle).HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetime())");
        });

        modelBuilder.Entity<Campaign>(entity =>
        {
            entity.HasKey(e => e.CampaignId).HasName("PK__Campaign__3F5E8A99845138B7");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.GoalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ImagePath).HasMaxLength(250);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RaisedAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Title).HasMaxLength(150);

            entity.HasOne(d => d.Cause).WithMany(p => p.Campaigns)
                .HasForeignKey(d => d.CauseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Campaigns__Cause__619B8048");

            entity.HasOne(d => d.Ngo).WithMany(p => p.Campaigns)
                .HasForeignKey(d => d.NgoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Campaigns__NgoId__60A75C0F");
        });

        modelBuilder.Entity<Cause>(entity =>
        {
            entity.HasKey(e => e.CauseId).HasName("PK__Causes__BC664A735985FDA7");

            entity.HasIndex(e => e.Name, "UQ__Causes__737584F654BE3D84").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(60);
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.HasKey(e => e.ContactMessageId).HasName("PK__ContactM__2B0D4DFC77FEE188");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Message).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Subject).HasMaxLength(200);
        });

        modelBuilder.Entity<Donation>(entity =>
        {
            entity.HasKey(e => e.DonationId).HasName("PK__Donation__C5082EFBC445A023");

            entity.HasIndex(e => e.CauseId, "IX_Donations_CauseId");

            entity.HasIndex(e => e.CreatedAt, "IX_Donations_CreatedAt");

            entity.HasIndex(e => e.NgoId, "IX_Donations_NgoId");

            entity.HasIndex(e => e.UserId, "IX_Donations_UserId");

            entity.HasIndex(e => e.ReceiptNo, "UQ__Donation__CC0B72A69A8A34A7").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.DonorCity).HasMaxLength(60);
            entity.Property(e => e.DonorEmail).HasMaxLength(150);
            entity.Property(e => e.DonorName).HasMaxLength(100);
            entity.Property(e => e.DonorPhone).HasMaxLength(20);
            entity.Property(e => e.Frequency)
                .HasMaxLength(10)
                .HasDefaultValue("One-time");
            entity.Property(e => e.PaymentMethod).HasMaxLength(20);
            entity.Property(e => e.ReceiptNo).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Cause).WithMany(p => p.Donations)
                .HasForeignKey(d => d.CauseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Donations__Cause__18EBB532");

            entity.HasOne(d => d.Ngo).WithMany(p => p.Donations)
                .HasForeignKey(d => d.NgoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Donations__NgoId__17F790F9");

            entity.HasOne(d => d.User).WithMany(p => p.Donations)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Donations__UserI__17036CC0");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("PK__Events__7944C8106A04A24E");

            entity.Property(e => e.City).HasMaxLength(60);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImagePath).HasMaxLength(250);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.Venue).HasMaxLength(150);

            entity.HasOne(d => d.Ngo).WithMany(p => p.Events)
                .HasForeignKey(d => d.NgoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Events__NgoId__787EE5A0");
        });

        modelBuilder.Entity<EventRegistration>(entity =>
        {
            entity.HasKey(e => e.EventRegistrationId).HasName("PK__EventReg__83225A92F236C599");

            entity.HasIndex(e => new { e.EventId, e.UserId }, "UQ_EventRegistrations").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Event).WithMany(p => p.EventRegistrations)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("FK__EventRegi__Event__7E37BEF6");

            entity.HasOne(d => d.User).WithMany(p => p.EventRegistrations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EventRegi__UserI__7F2BE32F");
        });

        modelBuilder.Entity<Faq>(entity =>
        {
            entity.HasKey(e => e.FaqId).HasName("PK__Faqs__9C741C43F4C3EBA9");

            entity.Property(e => e.Answer).HasMaxLength(1000);
            entity.Property(e => e.Category).HasMaxLength(30);
            entity.Property(e => e.IsPublished).HasDefaultValue(true);
            entity.Property(e => e.Question).HasMaxLength(250);
        });

        modelBuilder.Entity<GalleryItem>(entity =>
        {
            entity.HasKey(e => e.GalleryItemId).HasName("PK__GalleryI__E8AE10DAA2733088");

            entity.Property(e => e.Caption).HasMaxLength(250);
            entity.Property(e => e.ImagePath).HasMaxLength(250);
            entity.Property(e => e.Tag).HasMaxLength(100);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysdatetime())");
        });

        modelBuilder.Entity<Invitation>(entity =>
        {
            entity.HasKey(e => e.InvitationId).HasName("PK__Invitati__033C8DCF5194F01B");

            entity.Property(e => e.FriendEmail).HasMaxLength(150);
            entity.Property(e => e.SentAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValue("Sent");

            entity.HasOne(d => d.User).WithMany(p => p.Invitations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invitatio__UserI__31B762FC");
        });

        modelBuilder.Entity<Ngo>(entity =>
        {
            entity.HasKey(e => e.NgoId).HasName("PK__Ngos__94E56EE30592BF1E");

            entity.HasIndex(e => e.RegistrationNumber, "UQ__Ngos__E8864602DB6F98F1").IsUnique();

            entity.Property(e => e.ContactEmail).HasMaxLength(150);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.LogoPath).HasMaxLength(250);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.OperatingCities).HasMaxLength(150);
            entity.Property(e => e.RegistrationBody).HasMaxLength(10);
            entity.Property(e => e.RegistrationNumber).HasMaxLength(50);
            entity.Property(e => e.Website).HasMaxLength(250);

            entity.HasMany(d => d.Causes).WithMany(p => p.Ngos)
                .UsingEntity<Dictionary<string, object>>(
                    "NgoCause",
                    r => r.HasOne<Cause>().WithMany()
                        .HasForeignKey("CauseId")
                        .HasConstraintName("FK__NgoCauses__Cause__5DCAEF64"),
                    l => l.HasOne<Ngo>().WithMany()
                        .HasForeignKey("NgoId")
                        .HasConstraintName("FK__NgoCauses__NgoId__5CD6CB2B"),
                    j =>
                    {
                        j.HasKey("NgoId", "CauseId").HasName("PK__NgoCause__BF230A44DE678D38");
                        j.ToTable("NgoCauses");
                    });
        });

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.PartnerId).HasName("PK__Partners__39FD63128CCD64CE");

            entity.Property(e => e.Category).HasMaxLength(20);
            entity.Property(e => e.CompanyName).HasMaxLength(150);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LogoPath).HasMaxLength(250);
            entity.Property(e => e.Website).HasMaxLength(250);
        });

        modelBuilder.Entity<PresetAmount>(entity =>
        {
            entity.HasKey(e => e.PresetAmountId).HasName("PK__PresetAm__DC07EDF9909F7AC2");

            entity.HasIndex(e => e.Amount, "UQ__PresetAm__1029985A81687DCC").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Label).HasMaxLength(60);
        });

        modelBuilder.Entity<Programme>(entity =>
        {
            entity.HasKey(e => e.ProgrammeId).HasName("PK__Programm__BC5F63216787E461");

            entity.Property(e => e.Category).HasMaxLength(30);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImagePath).HasMaxLength(250);
            entity.Property(e => e.Location).HasMaxLength(150);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Upcoming");
            entity.Property(e => e.Title).HasMaxLength(150);

            entity.HasOne(d => d.Ngo).WithMany(p => p.Programmes)
                .HasForeignKey(d => d.NgoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Programme__NgoId__6D0D32F4");
        });

        modelBuilder.Entity<ProgrammeInterest>(entity =>
        {
            entity.HasKey(e => e.ProgrammeInterestId).HasName("PK__Programm__CB30801BE4E4B6BF");

            entity.HasIndex(e => new { e.ProgrammeId, e.UserId }, "UQ_ProgrammeInterests").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Programme).WithMany(p => p.ProgrammeInterests)
                .HasForeignKey(d => d.ProgrammeId)
                .HasConstraintName("FK__Programme__Progr__73BA3083");

            entity.HasOne(d => d.User).WithMany(p => p.ProgrammeInterests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Programme__UserI__74AE54BC");
        });

        modelBuilder.Entity<Query>(entity =>
        {
            entity.HasKey(e => e.QueryId).HasName("PK__Queries__5967F7DB3FDB639D");

            entity.Property(e => e.Category).HasMaxLength(30);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Message).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValue("Open");
            entity.Property(e => e.Subject).HasMaxLength(200);

            entity.HasOne(d => d.User).WithMany(p => p.Queries)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Queries__UserId__236943A5");
        });

        modelBuilder.Entity<QueryReply>(entity =>
        {
            entity.HasKey(e => e.QueryReplyId).HasName("PK__QueryRep__17826D6CAA065619");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Message).HasMaxLength(2000);

            entity.HasOne(d => d.Query).WithMany(p => p.QueryReplies)
                .HasForeignKey(d => d.QueryId)
                .HasConstraintName("FK__QueryRepl__Query__2A164134");
        });

        modelBuilder.Entity<SiteSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("PK__SiteSett__54372B1D32A3E4F2");

            entity.Property(e => e.SettingId).ValueGeneratedNever();
            entity.Property(e => e.DefaultCurrency)
                .HasMaxLength(10)
                .HasDefaultValue("PKR");
            entity.Property(e => e.FacebookUrl).HasMaxLength(250);
            entity.Property(e => e.InstagramUrl).HasMaxLength(250);
            entity.Property(e => e.OfficeAddress).HasMaxLength(250);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.PrimaryDonationUrl).HasMaxLength(250);
            entity.Property(e => e.ShowQuickDonate).HasDefaultValue(true);
            entity.Property(e => e.SupportEmail).HasMaxLength(150);
            entity.Property(e => e.Xurl)
                .HasMaxLength(250)
                .HasColumnName("XUrl");
            entity.Property(e => e.YoutubeUrl).HasMaxLength(250);
        });

        modelBuilder.Entity<TeamMember>(entity =>
        {
            entity.HasKey(e => e.TeamMemberId).HasName("PK__TeamMemb__C7C092E5201B41F1");

            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.RoleTitle).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CDC296F49");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534E7872C43").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.City).HasMaxLength(60);
            entity.Property(e => e.Country)
                .HasMaxLength(60)
                .HasDefaultValue("Pakistan");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Occupation).HasMaxLength(100);
            entity.Property(e => e.Organization).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Role)
                .HasMaxLength(10)
                .HasDefaultValue("Donor");
        });

        modelBuilder.Entity<VwDonationDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DonationDetails");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CauseName).HasMaxLength(60);
            entity.Property(e => e.DonorName).HasMaxLength(100);
            entity.Property(e => e.NgoName).HasMaxLength(150);
            entity.Property(e => e.PaymentMethod).HasMaxLength(20);
            entity.Property(e => e.ReceiptNo).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(10);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
