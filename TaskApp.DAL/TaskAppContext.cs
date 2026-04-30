using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using TaskApp.Model;

namespace TaskApp.DAL
{
    public class TaskAppContext : DbContext
    {
        public TaskAppContext(DbContextOptions<TaskAppContext> options) : base(options)
        {

        }

        public DbSet<GroceryPlanModel> GroceryPlans { get; set; }
        public DbSet<GroceryItemModel> GroceryItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GroceryItemModel>()
                .HasOne(x => x.GroceryPlan)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.PlanId);
        }
    }
}