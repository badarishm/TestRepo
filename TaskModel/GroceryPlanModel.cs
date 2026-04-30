using System.ComponentModel.DataAnnotations;
using TaskModel;

namespace TaskApp.Model
{
    public class GroceryPlanModel
    {
        [Key]
        public int PlanId { get; set; }

        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public string DishName { get; set; }

        public List<GroceryItemModel> Items { get; set; }
    }
}