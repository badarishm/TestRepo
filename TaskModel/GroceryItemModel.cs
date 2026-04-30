using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TaskApp.Model
{
    public class GroceryItemModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ItemId { get; set; }   // Primary key

        public string ItemName { get; set; }  

        public int PlanId { get; set; }   //  Foreign key

        [JsonIgnore]   
        public GroceryPlanModel? GroceryPlan { get; set; }

        //public GroceryPlanModel GroceryPlan { get; set; }

        //public List<GroceryItemModel> Items { get; set; }
    }
}