namespace CapstoneProjectPUSH.Views.Workouts;

public partial class ActiveWorkoutPage : ContentPage
{
    private readonly ActiveWorkoutViewModel _activeWorkoutViewModel;

    public ActiveWorkoutPage(ActiveWorkoutViewModel activeWorkoutViewModel)
    {
        InitializeComponent();

        _activeWorkoutViewModel = activeWorkoutViewModel;
        BindingContext = _activeWorkoutViewModel;

        // Top bar back arrow asks to discard
        Shell.SetBackButtonBehavior(this, new BackButtonBehavior
        {
            Command = _activeWorkoutViewModel.DiscardWorkoutCommand
        });
    }

    // Android system back asks to discard
    protected override bool OnBackButtonPressed()
    {
        _activeWorkoutViewModel.DiscardWorkoutCommand.Execute(null);
        return true;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Shell.Current.Navigating += OnShellNavigating;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Shell.Current.Navigating -= OnShellNavigating;

        // Safety net -- the timer never outlives the page
        _activeWorkoutViewModel.EndSession();
    }

    // Flyout, logout and any other Shell navigation asks to discard
    private async void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        if (!e.CanCancel)
        {
            _activeWorkoutViewModel.EndSession();
            return;
        }

        ShellNavigatingDeferral deferral = e.GetDeferral();

        try
        {
            bool canLeave = await _activeWorkoutViewModel.CanLeaveAsync();

            if (!canLeave)
            {
                e.Cancel();
            }
        }
        finally
        {
            deferral.Complete();
        }
    }
}