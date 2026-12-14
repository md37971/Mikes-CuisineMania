using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace RestaurantProjectBalzor {
    public class Meal {
        public List<Meal> meals { get; set; }
        Dictionary<string, string> ingredientsMap = new();

        //Return a dictionary of ingredients and measurements.
        public Dictionary<string, string> ingredientsList() {
            string[] ingredientList = {strIngredient1,strIngredient2,strIngredient3,strIngredient4,strIngredient5,strIngredient6,
                                        strIngredient7,strIngredient8,strIngredient9,strIngredient10,strIngredient11,
                                        strIngredient12,strIngredient13,strIngredient14,strIngredient15,strIngredient16,
                                        strIngredient17,strIngredient18,strIngredient19,strIngredient20};

            string[] measureList = {strMeasure1, strMeasure2, strMeasure3, strMeasure4, strMeasure5, strMeasure6,strMeasure7,strMeasure8, strMeasure9, strMeasure10,
                                    strMeasure11, strMeasure12, strMeasure13, strMeasure14, strMeasure15, strMeasure16,strMeasure17,strMeasure18, strMeasure19, strMeasure20};

            for (int i = 0; i < ingredientList.Length; i++) {
                if (!string.IsNullOrWhiteSpace(ingredientList[i]) && !string.IsNullOrWhiteSpace(measureList[i])) {
                    ingredientsMap.TryAdd(ingredientList[i], measureList[i]);
                }else {
                    ingredientsMap.TryAdd("", "");
                }
            }
                return ingredientsMap;
        }

        //Returns a valid link that links to an ingredient's image url and display it on the meal page for ingredients.
        public string strToItemLinkName(string str) {
            string newString = "";
            string[] strList = str.Split(' ');
            string url = "https://www.themealdb.com/images/ingredients/";

            if (strList.Length > 1) {
                for(int i = 0; i < strList.Length; i++) {
                    newString += strList[i];
                    if(i < strList.Length - 1) {
                        newString += "_";
                    }
                }
                return url+newString+".png";

            } else {
                return url+str+".png";
            }
        }

        //Makes a list of tags and returns a listed string.
        public string listTags(string tagOriginal) {
            string newString = "";
            string[] strList = tagOriginal.Split(',');

            if (strList.Length > 1) {
                for (int i = 0; i < strList.Length; i++) {
                    newString += strList[i];

                    if (i == strList.Length - 2) {
                        newString += " & ";
                    } else if (i < strList.Length - 1) {
                        newString += ", ";
                    }
                }
                return newString;
            } else {
                return tagOriginal;
            }
        }

        //Converting the date given from the API and parses for a date format to return a string date.
        public string convertToDate(string orginalDate) {
            string newStrDate = "";
            DateTime parseDate = DateTime.ParseExact(orginalDate, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            newStrDate = parseDate.ToString("MM/dd/yyyy h:mm tt");

            return newStrDate;
        }

        //Converts the link given from the API to an embeded youtube video and return a valid youtube link.
        public string validYTLink(string oldLink) {
            string embedLink = "https://www.youtube.com/embed/";
            string idStr = oldLink.Substring(oldLink.Length - 11, 11);

            return embedLink + idStr;
        }

        //All properties of a meal from the API.
        public string idMeal { get; set; }

        public string strMeal { get; set; }

        public string strMealAlternate { get; set; }

        public string strCategory { get; set; }

        public string strArea { get; set; }

        public string strCountry { get; set; }

        public string strInstructions { get; set; }

        public string strMealThumb { get; set; }

        public string strTags { get; set; }
        public string strYoutube { get; set; }

        public string strSource { get; set; }

        public string dateModified { get; set; }

        //Ingredients

        public string strIngredient1 { get; set; }

        public string strIngredient2 { get; set; }

        public string strIngredient3 { get; set; }

        public string strIngredient4 { get; set; }

        public string strIngredient5 { get; set; }

        public string strIngredient6 { get; set; }

        public string strIngredient7 { get; set; }

        public string strIngredient8 { get; set; }

        public string strIngredient9 { get; set; }

        public string strIngredient10 { get; set; }

        public string strIngredient11 { get; set; }

        public string strIngredient12 { get; set; }

        public string strIngredient13 { get; set; }

        public string strIngredient14 { get; set; }

        public string strIngredient15 { get; set; }

        public string strIngredient16 { get; set; }

        public string strIngredient17 { get; set; }

        public string strIngredient18 { get; set; }

        public string strIngredient19 { get; set; }

        public string strIngredient20 { get; set; }


        //Measurements of ingredients
        public string strMeasure1 { get; set; }

        public string strMeasure2 { get; set; }

        public string strMeasure3 { get; set; }

        public string strMeasure4 { get; set; }

        public string strMeasure5 { get; set; }

        public string strMeasure6 { get; set; }

        public string strMeasure7 { get; set; }

        public string strMeasure8 { get; set; }

        public string strMeasure9 { get; set; }

        public string strMeasure10 { get; set; }

        public string strMeasure11 { get; set; }

        public string strMeasure12 { get; set; }

        public string strMeasure13 { get; set; }

        public string strMeasure14 { get; set; }

        public string strMeasure15 { get; set; }

        public string strMeasure16 { get; set; }

        public string strMeasure17 { get; set; }

        public string strMeasure18 { get; set; }

        public string strMeasure19 { get; set; }

        public string strMeasure20 { get; set; }

    }
}
