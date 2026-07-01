using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketSystem.Models.Identity;
using TicketSystem.Models.Models;
using TicketSystem.Models.Tickets;

namespace TicketSystem.Data.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            // =========================
            // 🏢 DEPARTMENT
            // =========================
            builder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.Id);

                entity.Property(d => d.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasMany(d => d.Users)
                      .WithOne(u => u.Department)
                      .HasForeignKey(u => u.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(d => d.Tickets)
                      .WithOne(t => t.Department)
                      .HasForeignKey(t => t.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // 👤 APPLICATION USER (Identity)
            // =========================
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(u => u.FirstName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(u => u.LastName)
                      .HasMaxLength(100);

                //Created By Tickets
                entity.HasMany(u => u.CreatedTickets)
                .WithOne(t => t.CreatedBy)
                .HasForeignKey(t => t.CreatedById)
                .OnDelete(DeleteBehavior.SetNull);

                //Assigned Tickets
                entity.HasMany(u => u.AssignedTickets)
                .WithOne(t => t.AssignedTo)
                .HasForeignKey(t => t.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull);

                //TicketComments
                entity.HasMany(u => u.TicketComments)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.SetNull);

                //TicketAttachment
                entity.HasMany(u => u.UploadedAttachments)
                .WithOne(t => t.UploadedBy)
                .HasForeignKey(t => t.UploadedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

                //TicketHistory
                entity.HasMany(u => u.HistoryChanges)
                .WithOne(t => t.ChangedBy)
                .HasForeignKey(t => t.ChangedByUserId)
                .OnDelete(DeleteBehavior.SetNull);





            });
                // =========================
                // 🎫 TICKET
                // =========================
                builder.Entity<Ticket>(entity =>
                {
                    entity.HasKey(t => t.Id);

                    entity.Property(t => t.Title)
                          .IsRequired()
                          .HasMaxLength(200);

                    entity.Property(t => t.Description)
                          .IsRequired()
                          .HasMaxLength(2000);

                    entity.Property(t => t.CreatedAt)
                          .HasDefaultValueSql("GETDATE()");

                    // STATUS
                    entity.HasOne(t => t.TicketStatus)
                          .WithMany(s => s.Tickets)
                          .HasForeignKey(t => t.StatusId)
                          .OnDelete(DeleteBehavior.Restrict);

                    // PRIORITY
                    entity.HasOne(t => t.TicketPriority)
                          .WithMany(p => p.Tickets)
                          .HasForeignKey(t => t.PriorityId)
                          .OnDelete(DeleteBehavior.Restrict);

                    // DEPARTMENT
                    entity.HasOne(t => t.Department)
                          .WithMany(d => d.Tickets)
                          .HasForeignKey(t => t.DepartmentId)
                          .OnDelete(DeleteBehavior.Restrict);

                    // CREATED BY
                    entity.HasOne(t => t.CreatedBy)
                    .WithMany(u => u.CreatedTickets)
                    .HasForeignKey(t => t.CreatedById)
                    .OnDelete(DeleteBehavior.NoAction);

                    // ASSIGNED TO
                    entity.HasOne(t => t.AssignedTo)
                    .WithMany(u => u.AssignedTickets)
                    .HasForeignKey(t => t.AssignedToId)
                    .OnDelete(DeleteBehavior.NoAction);

                    // CATEGORY ID
                    entity.HasOne(t => t.TicketCategory)
                    .WithMany(c => c.Tickets)
                    .HasForeignKey(t => t.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                    //HASMANY
                    // COMMENTS
                    entity.HasMany(t => t.Comments)
                          .WithOne(c => c.Ticket)
                          .HasForeignKey(c => c.TicketId)
                          .OnDelete(DeleteBehavior.Cascade);

                    // HISTORY
                    entity.HasMany(t => t.History)
                          .WithOne(h => h.Ticket)
                          .HasForeignKey(h => h.TicketId)
                          .OnDelete(DeleteBehavior.Cascade);

                    // ATTACHMENTS
                    entity.HasMany(t => t.Attachments)
                          .WithOne(a => a.Ticket)
                          .HasForeignKey(a => a.TicketId)
                          .OnDelete(DeleteBehavior.Cascade);



                });




                // =========================
                // 📊 TICKET STATUS
                // =========================
                builder.Entity<TicketStatus>(entity =>
                {
                    entity.HasKey(s => s.Id);

                    entity.Property(s => s.Name)
                          .IsRequired()
                          .HasMaxLength(50);
                });

                // =========================
                // 🔥 TICKET PRIORITY
                // =========================
                builder.Entity<TicketPriority>(entity =>
                {
                    entity.HasKey(p => p.Id);

                    entity.Property(p => p.Name)
                          .IsRequired()
                          .HasMaxLength(50);
                });

                // =========================
                // 📂 TICKET CATEGORY
                // =========================
                builder.Entity<TicketCategory>(entity =>
                {
                    entity.HasKey(c => c.Id);

                    entity.Property(c => c.Name)
                          .IsRequired()
                          .HasMaxLength(100);

                    entity.HasOne(c => c.Department)
                          .WithMany(d => d.TicketCategories)
                          .HasForeignKey(c => c.DepartmentId)
                          .OnDelete(DeleteBehavior.Restrict);
                });


            // =========================
            // 💬 TICKET COMMENT
            // =========================
            builder.Entity<TicketComment>(entity =>
                {
                    entity.HasKey(c => c.Id);

                    entity.Property(c => c.Comment)
                          .IsRequired()
                          .HasMaxLength(2000);

                    entity.Property(c => c.CreatedAt)
                          .HasDefaultValueSql("GETDATE()");

                    entity.HasOne(c => c.Ticket)
                      .WithMany(t => t.Comments)
                      .HasForeignKey(c => c.TicketId)
                      .OnDelete(DeleteBehavior.NoAction);

                    entity.HasOne(c => c.User)
                        .WithMany(u => u.TicketComments)
                        .HasForeignKey(c => c.UserId) .OnDelete(DeleteBehavior.NoAction);

                });



            }



        public DbSet<ApplicationUser> ApplicationUsers { get; set; }





        // NEW MIGRATION
        public DbSet<Department> Departments { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketStatus> TicketStatuses { get; set; }
        public DbSet<TicketPriority> TicketPriorities { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }

        public DbSet<TicketAttachment> TicketAttachments { get; set; }

        public DbSet<TicketCategory> TicketCategories { get; set; }

        public DbSet<TicketHistory> TicketHistories { get; set; }

    }
}
