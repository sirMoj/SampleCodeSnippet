using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleCodeSnippet.IdempotentAPI.Entities {
    public class PaymentDbContext : DbContext {

        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PaymentModelTbl>(entity => {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<IdempotencyRecordsTbl>(entity => {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.HasIndex(e => e.idempotencyKey).IsUnique();
            });
        }

        public DbSet<PaymentModelTbl> Payment { get; set; }
        public DbSet<IdempotencyRecordsTbl> idempotencyRecords { get; set; }

    }
}
