namespace BSM352Odev2;

public partial class RenkSeciciPage : ContentPage
{
    private string aktifHexKod = "#808080";
    private readonly Random rnd = new Random();

    public RenkSeciciPage()
    {
        InitializeComponent();
        RengiGuncelle();
    }

    private void SldRenk_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    private void RengiGuncelle()
    {
        if (sldRed == null || sldGreen == null || sldBlue == null) return;

        int r = (int)Math.Round(sldRed.Value);
        int g = (int)Math.Round(sldGreen.Value);
        int b = (int)Math.Round(sldBlue.Value);

        lblRed.Text = r.ToString();
        lblGreen.Text = g.ToString();
        lblBlue.Text = b.ToString();

        aktifHexKod = $"#{r:X2}{g:X2}{b:X2}";
        lblHexKod.Text = aktifHexKod;

        SayfaKok.BackgroundColor = Color.FromRgb(r, g, b);
    }

    private async void BtnKopyala_Clicked(object? sender, EventArgs e)
    {
        await Clipboard.SetTextAsync(aktifHexKod);
        //uyarı oluşurtma
        await DisplayAlertAsync("Kopyalandı", $"{aktifHexKod}", "OK");
    }

    private void BtnRastgele_Clicked(object? sender, EventArgs e)
    {
        sldRed.Value = rnd.Next(0, 256);
        sldGreen.Value = rnd.Next(0, 256);
        sldBlue.Value = rnd.Next(0, 256);
    }
}