using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

using WC.Data.Command.Entities;


namespace WC.Data.Command.EFContext
{
    public partial class WcEdmsCommandContext : DbContext
    {
        public WcEdmsCommandContext()
        {
        }

        public WcEdmsCommandContext(DbContextOptions<WcEdmsCommandContext> options)
            : base(options)
        {
        }

        public virtual DbSet<BusinessUnit> BusinessUnits { get; set; } = null!;
        public virtual DbSet<Comment> Comments { get; set; } = null!;
        public virtual DbSet<Dmsrepository> Dmsrepositories { get; set; } = null!;
        public virtual DbSet<Document> Documents { get; set; } = null!;
        public virtual DbSet<DocumentSection> DocumentSections { get; set; } = null!;
        public virtual DbSet<DocumentSubsection> DocumentSubsections { get; set; } = null!;
        public virtual DbSet<GuidanceContent> GuidanceContents { get; set; } = null!;
        public virtual DbSet<Job> Jobs { get; set; } = null!;
        public virtual DbSet<JobMember> JobMembers { get; set; } = null!;
        public virtual DbSet<JobSectionMapping> JobSectionMappings { get; set; } = null!;
        public virtual DbSet<JobStatus> JobStatuses { get; set; } = null!;
        public virtual DbSet<LeaderAssignment> LeaderAssignments { get; set; } = null!;
        public virtual DbSet<Notification> Notifications { get; set; } = null!;
        public virtual DbSet<Role> Roles { get; set; } = null!;
        public virtual DbSet<SignOff> SignOffs { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<UserRole> UserRoles { get; set; } = null!;

        public DbSet<AuditActionType> AuditActionTypes => Set<AuditActionType>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<TeamAccessActionType> TeamAccessActionTypes => Set<TeamAccessActionType>();
        public DbSet<TeamAccessAuditLog> TeamAccessAuditLogs => Set<TeamAccessAuditLog>();
        public DbSet<AdminAuditLogGuidanceContent> AdminAuditLogGuidanceContents => Set<AdminAuditLogGuidanceContent>();
        public DbSet<AdminAuditLogUser> AdminAuditLogUsers => Set<AdminAuditLogUser>();
        public virtual DbSet<JobReopenRequest> JobReopenRequests { get; set; } = null!;
        public virtual DbSet<JobReopenActionTypes> JobReopenActionTypes { get; set; } = null!;
        public virtual DbSet<ArchivedJobReopenRequestAuditLog> ArchivedJobReopenRequestAuditLogs { get; set; } = null!;
        public virtual DbSet<JobStatusHistoryAuditLog> JobStatusHistoryAuditLogs { get; set; } = null!;
        public virtual DbSet<DeliverableInterimSectionSignOff> DeliverableInterimSectionSignOffs { get; set; } = null!;
        public virtual DbSet<JobEmployeeTimesheetDetails> JobEmployeeTimesheetDetails { get; set; } = null!;

        public DbSet<HistoricalJob> HistoricalJobs { get; set; }
        public DbSet<ReOpenDecisionEmail> ReOpenDecisionEmails { get; set; }
        public virtual DbSet<JobSyncFailureLog> JobSyncFailureLogs { get; set; } = null!;
        public virtual DbSet<JobSyncSuccessLog> JobSyncSuccessLogs { get; set; } = null!;
        public virtual DbSet<EmployeeSyncFailure> EmployeeSyncFailures { get; set; } = null!;

        public virtual DbSet<TimeSheetSyncLog> TimeSheetSyncLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BusinessUnit>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(100);
            });

            modelBuilder.Entity<Comment>(entity =>
            {
                entity.Property(e => e.CommentId).HasColumnName("CommentID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsResolved).HasDefaultValueSql("((0))");

                entity.Property(e => e.JobId).HasColumnName("JobID");

                entity.Property(e => e.ParentCommentId).HasColumnName("ParentCommentID");

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.IsEdited).HasDefaultValueSql("((0))");
                
                entity.Property(e => e.UpdatedAt).IsRequired(false);

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Comments__Create__467D75B8");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Comments__JobID__43A1090D");

                entity.HasOne(d => d.ParentComment)
                    .WithMany(p => p.InverseParentComment)
                    .HasForeignKey(d => d.ParentCommentId)
                    .HasConstraintName("FK__Comments__Parent__4589517F");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Comments__Sectio__44952D46");
            });

            modelBuilder.Entity<Dmsrepository>(entity =>
            {
                entity.HasKey(e => e.Dmsid)
                    .HasName("PK__DMSRepos__08B692678EA55CC7");

                entity.ToTable("DMSRepositories");

                entity.Property(e => e.Dmsid).HasColumnName("DMSId");

                entity.Property(e => e.ArchivedAt).HasColumnType("datetime");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Dmsnumber)
                    .HasMaxLength(20)
                    .HasColumnName("DMSNumber");

                entity.Property(e => e.JobId).HasColumnName("JobID");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.Dmsrepositories)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DMSReposi__JobID__32767D0B");
            });

            modelBuilder.Entity<Document>(entity =>
            {
                entity.Property(e => e.DocumentId).HasColumnName("DocumentID");

                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.Property(e => e.FileName).HasMaxLength(255);

                entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

                entity.Property(e => e.JobId).HasColumnName("JobID");

                entity.Property(e => e.RelativeFolderUrl)
                    .HasMaxLength(1000)
                    .HasColumnName("RelativeFolderURL");

                entity.Property(e => e.Remark).HasMaxLength(500);

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.SubsectionId).HasColumnName("SubsectionID");

                entity.Property(e => e.UploadedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany(p => p.DocumentDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK__Documents__Delet__40C49C62");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.Documents)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Documents__JobID__3B0BC30C");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.Documents)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Documents__Secti__3BFFE745");

                entity.HasOne(d => d.Subsection)
                    .WithMany(p => p.Documents)
                    .HasForeignKey(d => d.SubsectionId)
                    .HasConstraintName("FK__Documents__Subse__3CF40B7E");

                entity.HasOne(d => d.UploadedByNavigation)
                    .WithMany(p => p.DocumentUploadedByNavigations)
                    .HasForeignKey(d => d.UploadedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Documents__Uploa__3DE82FB7");
            });

            modelBuilder.Entity<DocumentSection>(entity =>
            {
                entity.HasKey(e => e.SectionId)
                    .HasName("PK__Document__80EF08927C7B9D9D");

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.SectionName).HasMaxLength(100);
            });

            modelBuilder.Entity<DocumentSubsection>(entity =>
            {
                entity.HasKey(e => e.SubsectionId)
                    .HasName("PK__Document__1F43A7445F9D9F96");

                entity.Property(e => e.SubsectionId).HasColumnName("SubsectionID");

                entity.Property(e => e.RelativeUrlForUpload).HasMaxLength(1000);

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.SubsectionName).HasMaxLength(100);

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.DocumentSubsections)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DocumentS__Secti__7EF6D905");
            });

            modelBuilder.Entity<GuidanceContent>(entity =>
            {
                entity.HasKey(e => e.GuidanceId)
                    .HasName("PK__Guidance__FBED6C861C6B924D");

                entity.ToTable("GuidanceContent");

                entity.Property(e => e.GuidanceId).HasColumnName("GuidanceID");

                entity.Property(e => e.BusinessUnitId).HasColumnName("BusinessUnitID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.UpdatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.BusinessUnit)
                    .WithMany(p => p.GuidanceContents)
                    .HasForeignKey(d => d.BusinessUnitId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__GuidanceC__Busin__6EC0713C");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.GuidanceContentCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__GuidanceC__Creat__719CDDE7");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.GuidanceContents)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__GuidanceC__Secti__6FB49575");

                entity.HasOne(d => d.UpdatedByNavigation)
                    .WithMany(p => p.GuidanceContentUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__GuidanceC__Updat__73852659");
            });

            modelBuilder.Entity<Job>(entity =>
            {
                entity.HasIndex(e => e.JobCode, "UQ__Jobs__ACF383B8C39FF775")
                    .IsUnique();

                entity.Property(e => e.JobId).HasColumnName("JobID");
                entity.Property(e => e.ErpJobId).HasColumnName("ErpJobId");

                entity.Property(e => e.BusinessUnitId).HasColumnName("BusinessUnitID");

                entity.Property(e => e.ClientName).HasMaxLength(255);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Erpstatus)
                    .HasMaxLength(10)
                    .HasColumnName("ERPStatus");

                entity.Property(e => e.JobCode).HasMaxLength(50);

                entity.Property(e => e.JobName).HasMaxLength(100);

                entity.Property(e => e.Solution).HasMaxLength(255);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.IsReopened)
                    .HasColumnName("IsReopened")
                    .HasColumnType("bit")
                    .IsRequired(false);

                entity.HasOne(d => d.BusinessUnit)
                    .WithMany(p => p.Jobs)
                    .HasForeignKey(d => d.BusinessUnitId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Jobs__BusinessUn__2704CA5F");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Jobs)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Jobs__Status__29E1370A");

                entity.Property(e => e.DraftDeliverableDate)
                        .HasColumnType("datetime");

                entity.Property(e => e.FinalDeliverableDate)
                    .HasColumnType("datetime");

                entity.Property(e => e.Location).HasMaxLength(100);

                entity.Property(e => e.FinalBilling)
                    .HasColumnName("FinalBilling")
                    .HasColumnType("decimal(10,2)");


                entity.Property(e => e.InterimBilling)
                    .HasColumnName("InterimBilling")
                    .HasColumnType("decimal(10,2)");
                    
                });

            modelBuilder.Entity<JobMember>(entity =>
            {
                entity.Property(e => e.JobMemberId).HasColumnName("JobMemberID");

                entity.Property(e => e.BusinessUnitId).HasColumnName("BusinessUnitID");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.JobId).HasColumnName("JobID");

                entity.Property(e => e.Remark).HasMaxLength(255);

                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.CreatedBy).HasDefaultValue(1);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("getdate()");
                entity.Property(e => e.UpdatedBy);
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("getdate()");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.JobMembers)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__JobMember__JobID__2CBDA3B5");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.JobMembers)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__JobMember__RoleI__2EA5EC27");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.JobMembers)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__JobMember__UserI__2DB1C7EE");


            });

            modelBuilder.Entity<JobSectionMapping>(entity =>
            {
                entity.HasKey(e => e.JobSectionId)
                    .HasName("PK__JobSecti__77ADE79E6CCBD693");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description).HasMaxLength(2000);

                entity.Property(e => e.JobId).HasColumnName("JobID");

                entity.Property(e => e.RelativeUrlForUpload).HasMaxLength(1000);

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.JobSectionMappings)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__JobSectio__JobID__36470DEF");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.JobSectionMappings)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__JobSectio__Secti__373B3228");
            });

            modelBuilder.Entity<JobStatus>(entity =>
            {
                entity.ToTable("JobStatus");

                entity.Property(e => e.CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.JobStatusName).HasMaxLength(100);
            });

            modelBuilder.Entity<LeaderAssignment>(entity =>
            {
                entity.Property(e => e.LeaderAssignmentId).HasColumnName("LeaderAssignmentID");

                entity.Property(e => e.AssignedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.BusinessUnitId).HasColumnName("BusinessUnitID");

                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.HasOne(d => d.AssignedByNavigation)
                    .WithMany(p => p.LeaderAssignmentAssignedByNavigations)
                    .HasForeignKey(d => d.AssignedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__LeaderAss__Assig__71D1E811");

                entity.HasOne(d => d.BusinessUnit)
                    .WithMany(p => p.LeaderAssignments)
                    .HasForeignKey(d => d.BusinessUnitId)
                    .HasConstraintName("FK__LeaderAss__Busin__70DDC3D8");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.LeaderAssignments)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__LeaderAss__RoleI__6FE99F9F");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.LeaderAssignmentUsers)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__LeaderAss__UserI__6EF57B66");
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(e => e.NotificationId).HasColumnName("NotificationID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsRead).HasDefaultValueSql("((0))");

                entity.Property(e => e.Message).HasMaxLength(500);

                entity.Property(e => e.Type).HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Notifications)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Notificat__UserI__75A278F5");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.RoleName).HasMaxLength(100);
            });

            modelBuilder.Entity<SignOff>(entity =>
            {
                entity.Property(e => e.SignOffId).HasColumnName("SignOffID");

                entity.Property(e => e.JobId).HasColumnName("JobID");

                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.SignedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Type).HasMaxLength(20);
                entity.Property(e => e.IsActive)
                      .HasDefaultValueSql("((1))");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.SignOffs)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__SignOffs__JobID__4B422AD5");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.SignOffs)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__SignOffs__RoleID__4E1E9780");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.SignOffs)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__SignOffs__Sectio__4C364F0E");

                entity.HasOne(d => d.SignedByNavigation)
                    .WithMany(p => p.SignOffs)
                    .HasForeignKey(d => d.SignedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__SignOffs__Signed__4D2A7347");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email, "UQ__Users__A9D10534320C0CED")
                    .IsUnique();

                entity.Property(e => e.CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Email).HasMaxLength(255);

                entity.Property(e => e.FirstName).HasMaxLength(150);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.LastName).HasMaxLength(150);

                entity.Property(e => e.ModifiedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.BusinessUnit).HasMaxLength(50);
                
                entity.Property(e => e.Designation).HasMaxLength(50);
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.Property(e => e.BusinessUnitId).HasColumnName("BusinessUnitID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.Property(e => e.UpdatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.UserRoleCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__UserRoles__Creat__18B6AB08");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.UserRoles)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__UserRoles__RoleI__16CE6296");

                entity.HasOne(d => d.UpdatedByNavigation)
                    .WithMany(p => p.UserRoleUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__UserRoles__Updat__1A9EF37A");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserRoleUsers)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__UserRoles__UserI__15DA3E5D");

            });

                // ============================
                // AuditActionType
                // ============================
                modelBuilder.Entity<AuditActionType>(entity =>
                {
                    entity.HasKey(a => a.ActionTypeId);
                    entity.Property(a => a.Action).IsRequired().HasMaxLength(100);
                });

                // ============================
                // AuditLog
                // ============================
                modelBuilder.Entity<AuditLog>(entity =>
                {
                    entity.ToTable("AuditLog", "dbo");
                    entity.HasKey(a => a.AuditId);

                    entity.Property(a => a.ActionTimeStamp)
                          .HasColumnType("datetime2(7)");

                    entity.Property(a => a.Remarks).HasMaxLength(500);

                    entity.HasOne(a => a.ActionType)
                          .WithMany(at => at.AuditLogs)
                          .HasForeignKey(a => a.ActionTypeId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(a => a.PerformedByUser)
                          .WithMany()
                          .HasForeignKey(a => a.PerformedByUserId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(a => a.Role)
                          .WithMany() // optional: could add AuditLogs collection in Role
                          .HasForeignKey(a => a.UserRoleId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(a => a.Job)
                          .WithMany()
                          .HasForeignKey(a => a.JobId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(a => a.Document)
                          .WithMany()
                          .HasForeignKey(a => a.DocumentId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(a => a.Section)
                          .WithMany()
                          .HasForeignKey(a => a.SectionId)
                          .OnDelete(DeleteBehavior.Restrict);

                    // Indexes for fast querying
                    entity.HasIndex(a => a.ActionTimeStamp);
                    entity.HasIndex(a => a.JobId);
                    entity.HasIndex(a => a.PerformedByUserId);
                });

                // ============================
                // TeamAccessActionType
                // ============================
                modelBuilder.Entity<TeamAccessActionType>(entity =>
                {
                    entity.HasKey(a => a.ActionTypeId);
                    entity.Property(a => a.Action).IsRequired().HasMaxLength(100);
                });

                // ============================
                // TeamAccessAuditLog
                // ============================
                modelBuilder.Entity<TeamAccessAuditLog>(entity =>
                {
                    entity.ToTable("TeamAccessAuditLog", "dbo");
                    entity.HasKey(a => a.AuditId);

                    entity.Property(a => a.ActionTimeStamp)
                          .HasColumnType("datetime2(7)");
                         

                    entity.Property(a => a.JobId).IsRequired();
                    entity.Property(a => a.Remarks).HasMaxLength(500);

                    entity.HasOne(a => a.ActionType)
                          .WithMany(at => at.TeamAccessAuditLogs)
                          .HasForeignKey(a => a.ActionTypeId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(d => d.Job)
                        .WithMany(p => p.TeamAccessAuditLogs)
                        .HasForeignKey(d => d.JobId)
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TeamAccessAudit_Job");

                    entity.HasOne(d => d.JobMember)
                        .WithMany(p => p.TeamAccessAuditLogs)
                        .HasForeignKey(d => d.JobMemberId)
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TeamAccessAudit_JobMember");

                    entity.HasOne(a => a.PerformedByUser)
                          .WithMany()
                          .HasForeignKey(a => a.PerformedByUserId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(a => a.MemberUser)
                          .WithMany()
                          .HasForeignKey(a => a.MemberUserId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(a => a.Role)
                          .WithMany() // optional: could add TeamAccessAuditLogs collection in Role
                          .HasForeignKey(a => a.UserRoleId)
                          .OnDelete(DeleteBehavior.Restrict);

                    // Indexes for fast querying
                    entity.HasIndex(a => a.ActionTimeStamp);
                    entity.HasIndex(a => a.JobId);
                    entity.HasIndex(a => a.MemberUserId);
                });

            modelBuilder.Entity<AdminAuditLogGuidanceContent>(entity =>
            {
                entity.ToTable("AdminAuditLogGuidanceContent", "dbo");
                entity.HasKey(e => e.AuditLogId);

                entity.Property(e => e.OldDescription)
                      .HasColumnType("nvarchar(max)");

                entity.Property(e => e.NewDescription)
                      .HasColumnType("nvarchar(max)");

                entity.Property(e => e.CreatedAt)
                      .HasColumnType("datetime2")
                      .IsRequired();

                entity.Property(e => e.ModifiedAt)
                      .HasColumnType("datetime2");

                // Relationships
                entity.HasOne(e => e.BusinessUnit)
                      .WithMany()
                      .HasForeignKey(e => e.BusinessUnitId)
                      .HasConstraintName("FK_AdminAuditLogGuidance_BusinessUnit")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Section)
                      .WithMany()
                      .HasForeignKey(e => e.SectionId)
                      .HasConstraintName("FK_AdminAuditLogGuidance_Section")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedBy);


                entity.Property(e => e.ModifiedBy);

                // Indexes
                entity.HasIndex(e => e.BusinessUnitId);
                entity.HasIndex(e => e.SectionId);
                entity.HasIndex(e => e.CreatedAt);
            });

            modelBuilder.Entity<AdminAuditLogUser>(entity =>
            {
                entity.ToTable("AdminAuditLogUsers", "dbo");

                entity.HasKey(e => e.AdminAuditLogId);

                entity.Property(e => e.AdminAuditLogId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Remarks)
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("(GETDATE())");

                entity.Property(e => e.ModifiedAt)
                    .HasDefaultValueSql("(GETDATE())");

                // ===============================
                // Foreign Keys & Relationships
                // ===============================
                entity.HasOne(e => e.BusinessUnit)
                    .WithMany()
                    .HasForeignKey(e => e.BusinessUnitId)
                    .HasConstraintName("FK_AdminAuditLogUsers_BusinessUnit");

                entity.HasOne(e => e.MemberUser)
                    .WithMany()
                    .HasForeignKey(e => e.MemberUserId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AdminAuditLogUsers_MemberUser");

                entity.HasOne(e => e.ActionType)
                    .WithMany()
                    .HasForeignKey(e => e.ActionTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AdminAuditLogUsers_ActionType");

                entity.HasOne(e => e.PerformedByUser)
                    .WithMany()
                    .HasForeignKey(e => e.PerformedByUserId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AdminAuditLogUsers_PerformedBy");

                entity.HasOne(e => e.Role)
                    .WithMany()
                    .HasForeignKey(e => e.MemberRoleId)
                    .HasConstraintName("FK_AdminAuditLogUsers_Role");
            });


            modelBuilder.Entity<AdminAuditLogUsersActionType>(entity =>
            {
                entity.ToTable("AdminAuditLogUsersActionType", "dbo");

                entity.HasKey(e => e.ActionTypeId);

                entity.Property(e => e.Action)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(e => e.Action)
                    .IsUnique();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.Description)
                    .HasMaxLength(500);

                // Optional: one-to-many with AdminAuditLogUsers
                entity.HasMany(e => e.AdminAuditLogUsers)
                    .WithOne(u => u.ActionType)
                    .HasForeignKey(u => u.ActionTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_AdminAuditLogUsers_ActionType");
            });
         
            modelBuilder.Entity<JobReopenActionTypes>(entity =>
            {
                entity.HasKey(e => e.JobReopenActionTypeId);
                entity.Property(e => e.ActionName).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<JobReopenRequest>(entity =>
            {
                entity.ToTable("JobReopenRequests");

                entity.HasKey(e => e.JobReopenRequestId);

                entity.Property(e => e.JobReopenRequestId).HasColumnName("JobReopenRequestId");
                entity.Property(e => e.JobId).HasColumnName("JobId").IsRequired();
                entity.Property(e => e.ReopenReason).HasColumnName("ReopenReason").HasMaxLength(250).IsRequired();
                entity.Property(e => e.JobReopenActionTypeId).HasColumnName("JobReopenActionTypeId").IsRequired();
                entity.Property(e => e.RejectionReason).HasColumnName("RejectionReason").HasMaxLength(250);
                entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime").IsRequired();
                entity.Property(e => e.CreatedBy).HasColumnName("CreatedBy").IsRequired();
                entity.Property(e => e.CreatedByRoleId).HasColumnName("CreatedByRoleId").IsRequired();
                entity.Property(e => e.ModifiedAt).HasColumnName("ModifiedAt").HasColumnType("datetime");
                entity.Property(e => e.ModifiedBy).HasColumnName("ModifiedBy");

                // -----------------------
                // Foreign Keys
                // -----------------------
                entity.HasOne(d => d.Job)
                      .WithMany(p => p.JobReopenRequests)
                      .HasForeignKey(d => d.JobId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_JobReopenRequests_Jobs");


                entity.Property(e => e.JobReopenActionTypeId)
                              .HasColumnName("JobReopenActionTypeId")
                              .IsRequired();

                // FK to JobReopenActionTypes
                entity.HasOne(d => d.JobReopenActionTypes)
                      .WithMany(p => p.JobReopenRequests)
                      .HasForeignKey(d => d.JobReopenActionTypeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_JobReopenRequests_JobReopenActionTypes");
            });

            modelBuilder.Entity<ArchivedJobReopenRequestAuditLog>(entity =>
            {
                entity.HasKey(e => e.AuditLogId);
                entity.Property(e => e.Remark).HasMaxLength(100).IsRequired();

                entity.HasOne(d => d.Job)
                      .WithMany(p => p.ArchivedJobReopenRequestAuditLogs)
                      .HasForeignKey(d => d.JobId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_ArchivedJobReopenRequestAuditLogs_Jobs");
            });

       
            modelBuilder.Entity<JobStatusHistoryAuditLog>(entity =>
            {
                entity.HasKey(e => e.JobStatusHistoryAuditLogId);

                entity.Property(e => e.JobId).HasColumnName("JobId");

                entity.HasOne(e => e.Job)
                    .WithMany(j => j.JobStatusHistoryAuditLogs)
                    .HasForeignKey(e => e.JobId)
                    .HasConstraintName("FK_JobStatusHistoryAuditLogs_Jobs");

                entity.HasOne(e => e.JobStatus)
                    .WithMany()
                    .HasForeignKey(e => e.JobStatusId)
                    .HasConstraintName("FK_JobStatusHistoryAuditLogs_JobStatus");
            });

            modelBuilder.Entity<HistoricalJob>(entity =>
            {
                entity.HasIndex(e => e.JobId, "IX_HistoricalJobs_JobId");

                entity.HasIndex(e => e.JobCode, "UQ__Jobs__ACF383B8C39FF777")
                    .IsUnique();

                entity.Property(e => e.ActualHours).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.BudgetedHours).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Buname)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BUName");

                entity.Property(e => e.BusinessUnitId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BusinessUnitID");

                entity.Property(e => e.ClientId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ClientID");

                entity.Property(e => e.ClientName).HasMaxLength(255);

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.Property(e => e.ElActualHours)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("EL_Actual_Hours");

                entity.Property(e => e.ElId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EL_ID");

                entity.Property(e => e.ElName)
                    .HasMaxLength(255)
                    .HasColumnName("EL_Name");

                entity.Property(e => e.EnquiryNumber).HasMaxLength(50);

                entity.Property(e => e.EpActualHours)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("EP_Actual_Hours");

                entity.Property(e => e.EpId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EP_ID");

                entity.Property(e => e.EpName)
                    .HasMaxLength(255)
                    .HasColumnName("EP_Name");

                entity.Property(e => e.EqrActualHours)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("EQR_Actual_Hours");

                entity.Property(e => e.EqrId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EQR_ID");

                entity.Property(e => e.EqrName)
                    .HasMaxLength(255)
                    .HasColumnName("EQR_Name");

                entity.Property(e => e.Erpstatus)
                    .HasMaxLength(10)
                    .HasColumnName("ERPStatus");

                entity.Property(e => e.EtActualHours)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("ET_ACTUAL_HOURS");

                entity.Property(e => e.JobCode).HasMaxLength(50);

                entity.Property(e => e.JobId)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.JobName).HasMaxLength(100);

                entity.Property(e => e.Location)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.LocationId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LocationID");

                entity.Property(e => e.LocationSub)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Offering).HasMaxLength(500);

                entity.Property(e => e.OfferingId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("OfferingID");

                entity.Property(e => e.OfferingName)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.Solution).HasMaxLength(255);

                entity.Property(e => e.SolutionId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SolutionID");

                entity.Property(e => e.TDays).HasColumnName("T_DAYS");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.FinalBilling)
                   .HasColumnName("FinalBilling")
                   .HasColumnType("decimal(10,2)");


                entity.Property(e => e.InterimBilling)
                    .HasColumnName("InterimBilling")
                    .HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<JobEmployeeTimesheetDetails>(entity =>
            {
                entity.ToTable("JobEmployeeTimesheetDetails");

                entity.HasKey(e => e.JobEmployeeTimesheetDetailsId);

                entity.Property(e => e.ActualHours)
                    .HasColumnType("decimal(10,2)");

                // FK: JobId
                entity.HasOne(e => e.Job)
                    .WithMany()
                    .HasForeignKey(e => e.JobId)
                    .OnDelete(DeleteBehavior.Cascade);

                // FK: UserId
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<DeliverableInterimSectionSignOff>(entity =>
            {
                entity.ToTable("DeliverableInterimSectionSignOffs");

                entity.HasKey(e => e.SignOffId);

                entity.Property(e => e.SignOffId).HasColumnName("SignOffID");

                entity.Property(e => e.JobId).HasColumnName("JobID");
                entity.Property(e => e.SectionId).HasColumnName("SectionID");
                entity.Property(e => e.DocumentId).HasColumnName("DocumentID");
                entity.Property(e => e.SignedBy).HasColumnName("SignedBy");
                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.Property(e => e.SignedAt)
                      .HasColumnType("datetime");

                entity.Property(e => e.IsActive)
                      .HasDefaultValueSql("((1))");

                // -----------------------------
                // Relationships (Query side)
                // -----------------------------

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.DeliverableInterimSectionSignOffs)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DISSO_JobID");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.DeliverableInterimSectionSignOffs)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DISSO_SectionID");

                entity.HasOne(d => d.Document)
                    .WithMany(p => p.DeliverableInterimSectionSignOffs)
                    .HasForeignKey(d => d.DocumentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DISSO_DocumentID");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.DeliverableInterimSectionSignOffs)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DISSO_RoleID");

                entity.HasOne(d => d.SignedByUser)
                    .WithMany(p => p.DeliverableInterimSectionSignOffs)
                    .HasForeignKey(d => d.SignedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DISSO_SignedBy");
            });

            modelBuilder.Entity<ReOpenDecisionEmail>(entity =>
            {
                entity.ToTable("ReOpenDecisionEmail", "dbo");
                entity.HasKey(e => e.ReOpenDecisionEmailId);

                entity.Property(e => e.EncryptedToken)
                      .IsRequired()
                      .HasMaxLength(500);

                entity.Property(e => e.Expiry)
                      .IsRequired();

                entity.Property(e => e.JobId)
                      .IsRequired();
            });

            modelBuilder.Entity<JobSyncFailureLog>(entity =>
            {
                entity.ToTable("JobSyncFailureLog", "dbo");
                entity.HasKey(e => e.JobSyncFailureLogId);
                entity.Property(e => e.JobId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.JobCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Reason).IsRequired().HasMaxLength(200);
            });
            modelBuilder.Entity<JobSyncSuccessLog>(entity =>
            {
                entity.ToTable("JobSyncSuccessLog", "dbo");
                entity.HasKey(e => e.JobSyncSuccessLogId);
                entity.Property(e => e.JobId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.JobCode).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<EmployeeSyncFailure>(entity =>
            {
                entity.ToTable("EmployeeSyncFailure", "dbo");
                entity.HasKey(e => e.EmployeeSyncFailureId);
                entity.Property(e => e.EmployeeId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.FailureReason).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<ApiExecutionSummary>()
            .HasNoKey()
            .ToView(null);

            modelBuilder.Entity<TimeSheetSyncLog>(entity =>
            {
                entity.ToTable("TimeSheetSyncLog", "dbo");
                entity.HasKey(e => e.TimeSheetSyncLogId);
                entity.Property(e => e.JobId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.FailureReason).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Exception).HasMaxLength(500);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
