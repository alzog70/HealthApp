using System;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace HealthApp
{
    public partial class FoodPage : ContentPage
    {
        ObservableCollection<FoodItem> foodItems = new ObservableCollection<FoodItem>();

        public FoodPage()
        {
            InitializeComponent();
            FoodListView.ItemsSource = foodItems;
        }

        private void OnAddFoodClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(FoodEntry.Text))
            {
                string foodName = FoodEntry.Text;
                string rating = GetFoodRating(foodName);

                foodItems.Add(new FoodItem { Name = foodName, Rating = rating });
                FoodEntry.Text = string.Empty;
            }
        }

        private string GetFoodRating(string food)
        {
            food = food.ToLower();

            if (food.Contains("salad") || food.Contains("fruit") || food.Contains("vegetable") ||
                food.Contains("carrot") || food.Contains("broccoli") || food.Contains("spinach") ||
                food.Contains("kale") || food.Contains("apple") || food.Contains("banana") ||
                food.Contains("berries") || food.Contains("orange") || food.Contains("grape") ||
                food.Contains("avocado") || food.Contains("chicken") || food.Contains("turkey") ||
                food.Contains("fish") || food.Contains("salmon") || food.Contains("tuna") ||
                food.Contains("oatmeal") || food.Contains("nuts") || food.Contains("almonds") ||
                food.Contains("walnuts") || food.Contains("greek yogurt") || food.Contains("eggs") ||
                food.Contains("quinoa") || food.Contains("brown rice") || food.Contains("sweet potato") ||
                food.Contains("smoothie") || food.Contains("olive oil") || food.Contains("hummus"))
            {
                return "✅ Good";
            }

            // 🟡 Moderately healthy / Okay options
            else if (food.Contains("bread") || food.Contains("rice") || food.Contains("pasta") ||
                    food.Contains("wrap") || food.Contains("burrito") || food.Contains("sandwich") ||
                    food.Contains("taco") || food.Contains("noodles") || food.Contains("cheese") ||
                    food.Contains("milk") || food.Contains("yogurt") || food.Contains("potato") ||
                    food.Contains("cereal") || food.Contains("juice") || food.Contains("granola") ||
                    food.Contains("burger") || food.Contains("beef") || food.Contains("ham") ||
                    food.Contains("sausage") || food.Contains("hot dog") || food.Contains("peanut butter") ||
                    food.Contains("energy bar") || food.Contains("protein bar") || food.Contains("fried rice"))
            {
                return "🟡 Okay";
            }

            // 🔴 Unhealthy / Less healthy options
            else if (food.Contains("cake") || food.Contains("soda") || food.Contains("candy") ||
                    food.Contains("chips") || food.Contains("fries") || food.Contains("cookie") ||
                    food.Contains("donut") || food.Contains("ice cream") || food.Contains("burger king") ||
                    food.Contains("mcdonald") || food.Contains("pizza") || food.Contains("bacon") ||
                    food.Contains("nacho") || food.Contains("hot dog") || food.Contains("cupcake") ||
                    food.Contains("chocolate") || food.Contains("milkshake") || food.Contains("fried") ||
                    food.Contains("butter") || food.Contains("whipped cream") || food.Contains("energy drink") ||
                    food.Contains("beer") || food.Contains("alcohol"))
            {
                return "🔴 Try Healthier";
            }

            // ⚪ Unknown / Unclassified
            else
            {
                return "⚪ Unknown";
            }
        }

        // Navigation buttons
        private async void OnFoodClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///FoodPage");
        }

        private async void OnWorkoutClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///MainPage");
        }
    }

    // Model
    public class FoodItem
    {
        public string Name { get; set; }
        public string Rating { get; set; }
    }
}
