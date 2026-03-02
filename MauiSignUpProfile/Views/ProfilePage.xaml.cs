namespace MauiSignUpProfile.Views;

[QueryProperty(nameof(Username), "username")]
[QueryProperty(nameof(Email), "email")]
public partial class ProfilePage : ContentPage
{
    private string _username = "";
    private string _email = "";

    public string Username
    {
        get => _username;
        set
        {
            _username = value ?? "";
            UsernameLabel.Text = _username;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            _email = value ?? "";
            EmailLabel.Text = _email;
        }
    }

    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//signup");
    }
}
