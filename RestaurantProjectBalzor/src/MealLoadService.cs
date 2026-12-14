using System.Globalization;
using System.Net.Http.Json;
using System.Runtime.ConstrainedExecution;
using static System.Net.WebRequestMethods;

namespace RestaurantProjectBalzor {
    public class MealLoadService {
        //Creates a list and total number of meals to show in the menu.
        public static int numToList = 35;
        public List<MealItem> meals { get; set; }
        public List<int> idNumbers = new List<int>();

        public async Task getFoodItemDB() { //Method to fetch a number of meals.
            Console.WriteLine("Fetching foods from the meal database...");
            HttpClient client = new HttpClient();
            for (int i = 0; i < numToList; i++) {
                await fetchMeal(client, i);
            }
            Console.WriteLine("FETCHING COMPLETED");
        }

        public async Task fetchMeal(HttpClient client, int i) { //Method to fetch a JSON of a meal from the API.
            try {
                string apiURL = "https://www.themealdb.com/api/json/v1/1/random.php";
                MealLoadService messageFetch = await client.GetFromJsonAsync<MealLoadService>(apiURL);
                    if (messageFetch != null) {
                    //Index method to see if a meal's ID number is unique to IDnumbers. If unique, then we add a number to the idNumbers list.
                        if (searchIndex(messageFetch.meals[0].idMeal) < 0) {
                            idNumbers.Add(Int32.Parse(messageFetch.meals[0].idMeal));
                            Console.WriteLine($"{i + 1}) Successfully fetched: {messageFetch.meals[0].idMeal}-{messageFetch.meals[0].strMeal}");
                            MealStorage.meals.Add(messageFetch.meals[0]);
                        }else {
                            //Recursively fetch another unique meal if the ID already exists in idNumbers list.
                            Console.WriteLine(messageFetch.meals[0].idMeal + ": Meal ID already exists, fetching for another meal...");
                            await fetchMeal(client, i);
                            return;
                        }
                    } else {
                        Console.WriteLine("Failed to fetch from API.");
                    }
            } catch (HttpRequestException e) {
                Console.WriteLine("EXCEPTION OCURRED (FAILED TO FETCH): " + e);
            }
        }

        public int searchIndex(string foodIDNumber) {
            //Perform binary search to search if a value exists in the idNumbers list or not.
            idNumbers.Sort();
            int convertToInt = Int32.Parse(foodIDNumber);
            if(idNumbers.Count > 0) {
                int indexPosition = idNumbers.BinarySearch(convertToInt);
                if (indexPosition >= 0) {
                    return indexPosition;
                }
            }
            return -1;
        }
    }
}
