using TaskApp.Model;

namespace TaskApp.Service
{
    public interface IGroceryService
    {
        Task<GroceryPlanModel> CreatePlan(GroceryPlanModel model);
        Task<List<GroceryPlanModel>> GetByUser(int userId);
        Task<List<GroceryPlanModel>> GetByDate(int userId, DateTime date);
    }
}