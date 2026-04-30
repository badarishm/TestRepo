using TaskApp.Service;
using Microsoft.EntityFrameworkCore;
using TaskApp.DAL;
using TaskApp.Model;

namespace TaskApp.Service
{
    public class GroceryService : IGroceryService
    {
        private readonly TaskAppContext _context;

        public GroceryService(TaskAppContext context)
        {
            _context = context;
        }

        public async Task<GroceryPlanModel> CreatePlan(GroceryPlanModel model)
        {
            _context.GroceryPlans.Add(model);
            await _context.SaveChangesAsync();

            foreach (var item in model.Items)
            {
                item.PlanId = model.PlanId;
                _context.GroceryItems.Add(item);
            }

            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<List<GroceryPlanModel>> GetByUser(int userId)
        {
            return await _context.GroceryPlans
                .Where(x => x.UserId == userId)
                .Include(x => x.Items)
                .ToListAsync();
        }

        public async Task<List<GroceryPlanModel>> GetByDate(int userId, DateTime date)
        {
            return await _context.GroceryPlans
                .Where(x => x.UserId == userId && x.Date.Date == date.Date)
                .Include(x => x.Items)
                .ToListAsync();
        }
    }
}