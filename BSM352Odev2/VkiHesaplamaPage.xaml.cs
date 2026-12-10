namespace BSM352Odev2;

public partial class VkiHesaplamaPage : ContentPage
{
    public VkiHesaplamaPage()
    {
        InitializeComponent();
        VkiHesapla();
    }

    private void SldDeger_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    private void VkiHesapla()
    {
        if (sldKilo == null || sldBoy == null) return;

        double kilo = Math.Round(sldKilo.Value, 1);
        double boyCm = Math.Round(sldBoy.Value, 1);

        lblKilo.Text = $"{kilo:F1} kg";
        lblBoy.Text = $"{boyCm:F1} cm";

        if (boyCm <= 0 || kilo <= 0) return;

        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        lblVki.Text = $"VKİ: {vki:F2}";

        string durum;
        Color renk;
        //aralıklar
        if (vki < 16)
        {
            durum = "İleri Düzeyde Zayıf";
            renk = Colors.DodgerBlue;
        }
        else if (vki < 17)
        {
            durum = "Orta Düzeyde Zayıf";
            renk = Colors.DeepSkyBlue;
        }
        else if (vki < 18.5)
        {
            durum = "Hafif Düzeyde Zayıf";
            renk = Colors.Teal;
        }
        else if (vki < 25)
        {
            durum = "Normal Kilolu";
            renk = Colors.SeaGreen;
        }
        else if (vki < 30)
        {
            durum = "Hafif Şişman / Fazla Kilolu";
            renk = Colors.Orange;
        }
        else if (vki < 35)
        {
            durum = "1. Derece Obez";
            renk = Colors.OrangeRed;
        }
        else if (vki < 40)
        {
            durum = "2. Derece Obez";
            renk = Colors.Red;
        }
        else
        {
            durum = "3. Derece Obez / Morbid Obez";
            renk = Colors.DarkRed;
        }

        lblDurum.Text = durum;
        lblDurum.TextColor = renk;
    }
}