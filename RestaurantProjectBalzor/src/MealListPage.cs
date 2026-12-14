using System.Data;

namespace RestaurantProjectBalzor {
    public static class MealStorage {
        public static List<MealItem> meals { get; set; } = new(); //To store meals for displaying menu of meals.
        public static List<SavedItem> savedMeals { get; set;  } = new(); //To store saved meals when a user saves a meal from its page.
    }

    public class SavedItem : MealItem { //Inherits from the MealItem class along with new fields for saving meals.
        //Extra Fields with savedMealsList

        public string savedDate { get; set; }

        public string savedTime { get; set; }

        //Constructor for adding saved food
        public SavedItem(string idMeal, string strMeal, string strMealThumb, string strCategory, string savedDate, string savedTime) {
            this.idMeal = idMeal;
            this.strMeal = strMeal;
            this.strMealThumb = strMealThumb;
            this.strCategory = strCategory;
            this.savedDate = savedDate;
            this.savedTime = savedTime;
        }
    }

    public class MealItem : Meal { //Inheriting from the Meal class. This is what's displayed in the menu and home page.
        private static Random rand = new Random();
        public static int randomLocation = rand.Next(0, MealLoadService.numToList);

        //Sets a limit of characters in the food name.
        public string trimFoodName(string foodName) {
            string newStr = string.Empty;
            int characterLimit = 28;

            if (foodName.Length >= characterLimit + 3) {
                newStr = foodName.Substring(0, characterLimit) + "...";
                return newStr;
            }

            return foodName;
        }

    }

}
