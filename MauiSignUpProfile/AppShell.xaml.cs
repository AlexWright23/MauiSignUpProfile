using MauiSignUpProfile.Views;

namespace MauiSignUpProfile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("signup", typeof(SignupPage));
        Routing.RegisterRoute("profile", typeof(ProfilePage));
    }
}
