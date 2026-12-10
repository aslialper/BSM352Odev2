namespace BSM352Odev2;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        ButonMetniniGuncelle();
    }

    private void BtnTema_Clicked(object? sender, EventArgs e)
    {
        bool suAnKoyuMu = Application.Current!.UserAppTheme == AppTheme.Dark;

        if (suAnKoyuMu)
        {
            Application.Current.UserAppTheme = AppTheme.Light;
            Preferences.Default.Set("tema", "Light");
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
            Preferences.Default.Set("tema", "Dark");
        }

        ButonMetniniGuncelle();
    }

    private void ButonMetniniGuncelle()
    {
        bool koyu = Application.Current?.UserAppTheme == AppTheme.Dark;
        btnTema.Text = koyu ? "☀️ Açık Moda Geç" : "🌙 Koyu Moda Geç";
    }
}