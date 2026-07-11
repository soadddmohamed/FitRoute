using FitRoute.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace FitRoute.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Set by Identity/Session layer at request start (simple manual tenant filter for now)
        public int? CurrentGymId { get; set; } = null;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Gym> Gyms { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<GymSubscription> GymSubscriptions { get; set; }
        public DbSet<GymPayment> GymPayments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<MemberMembership> MemberMemberships { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<FreezeRequest> FreezeRequests { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Gym -> Users ----------
            modelBuilder.Entity<User>()
                .HasOne(u => u.Gym)
                .WithMany(g => g.Users)
                .HasForeignKey(u => u.GymId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Trainer (User) 1-M Member (User) self-reference ----------
            modelBuilder.Entity<User>()
                .HasOne(u => u.Trainer)
                .WithMany(u => u.AssignedMembers)
                .HasForeignKey(u => u.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Gym -> GymSubscription ----------
            modelBuilder.Entity<GymSubscription>()
                .HasOne(gs => gs.Gym)
                .WithMany(g => g.GymSubscriptions)
                .HasForeignKey(gs => gs.GymId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- SubscriptionPlan -> GymSubscription ----------
            modelBuilder.Entity<GymSubscription>()
                .HasOne(gs => gs.SubscriptionPlan)
                .WithMany(sp => sp.GymSubscriptions)
                .HasForeignKey(gs => gs.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- GymSubscription -> GymPayment ----------
            modelBuilder.Entity<GymPayment>()
                .HasOne(gp => gp.GymSubscription)
                .WithMany(gs => gs.GymPayments)
                .HasForeignKey(gp => gp.GymSubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Gym -> MembershipPlan ----------
            modelBuilder.Entity<MembershipPlan>()
                .HasOne(mp => mp.Gym)
                .WithMany(g => g.MembershipPlans)
                .HasForeignKey(mp => mp.GymId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- User(Member) -> MemberMembership ----------
            modelBuilder.Entity<MemberMembership>()
                .HasOne(mm => mm.User)
                .WithMany(u => u.MemberMemberships)
                .HasForeignKey(mm => mm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- MembershipPlan -> MemberMembership ----------
            modelBuilder.Entity<MemberMembership>()
                .HasOne(mm => mm.MembershipPlan)
                .WithMany(mp => mp.MemberMemberships)
                .HasForeignKey(mm => mm.MembershipPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- MemberMembership -> FreezeRequest ----------
            modelBuilder.Entity<FreezeRequest>()
                .HasOne(fr => fr.MemberMembership)
                .WithMany(mm => mm.FreezeRequests)
                .HasForeignKey(fr => fr.MemberMembershipId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Attendance: Member + Receptionist (both User, no cascade collision) ----------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Member)
                .WithMany(u => u.AttendancesAsMember)
                .HasForeignKey(a => a.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Receptionist)
                .WithMany(u => u.AttendancesRecordedByReceptionist)
                .HasForeignKey(a => a.ReceptionistId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Gym -> Transaction ----------
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Gym)
                .WithMany(g => g.Transactions)
                .HasForeignKey(t => t.GymId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- User -> Notification ----------
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- User -> ActivityLog ----------
            modelBuilder.Entity<ActivityLog>()
                .HasOne(al => al.User)
                .WithMany(u => u.ActivityLogs)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Decimal precision ----------
            modelBuilder.Entity<SubscriptionPlan>().Property(p => p.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<GymPayment>().Property(p => p.Amount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<MembershipPlan>().Property(p => p.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Transaction>().Property(p => p.Amount).HasColumnType("decimal(18,2)");

            // ---------- MULTI-TENANT GLOBAL QUERY FILTERS ----------
            // NOTE: CurrentGymId is set manually per-request (e.g. in a middleware/service) in the Auth module.
            modelBuilder.Entity<User>().HasQueryFilter(u => CurrentGymId == null || u.GymId == CurrentGymId);
            modelBuilder.Entity<MembershipPlan>().HasQueryFilter(mp => CurrentGymId == null || mp.GymId == CurrentGymId);
            modelBuilder.Entity<Transaction>().HasQueryFilter(t => CurrentGymId == null || t.GymId == CurrentGymId);
            modelBuilder.Entity<GymSubscription>().HasQueryFilter(gs => CurrentGymId == null || gs.GymId == CurrentGymId);
        }
    }
}