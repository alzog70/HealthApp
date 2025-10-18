namespace HealthApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        var workouts = new List<WorkoutCategory>
        {
            new WorkoutCategory { Category = "Upper Body", Description = "Push-ups, pull-ups, dumbbell curls" },
            new WorkoutCategory { Category = "Lower Body", Description = "Squats, lunges, calf raises" },
            new WorkoutCategory { Category = "Cardio", Description = "Running, cycling, jump rope" },
            new WorkoutCategory { Category = "Core", Description = "Planks, crunches, leg raises" }
        };

        WorkoutList.ItemsSource = workouts;
    }

    private async void OnFoodClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///FoodPage");

    }

    private async void OnWorkoutClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Workouts", "Here is your workout list!", "Great!");
    }
}


public class WorkoutCategory
{
    public string Category { get; set; }
    public string Description { get; set; }
}
