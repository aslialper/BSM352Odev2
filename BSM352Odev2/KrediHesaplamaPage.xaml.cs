using System.Globalization;

namespace BSM352Odev2;

public partial class KrediHesaplamaPage : ContentPage
{
    public KrediHesaplamaPage()
    {
        InitializeComponent();
    }

    // Slider kaydırıldıkça vade etiketini anlık güncelleme
    private void SldVade_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        int vade = (int)Math.Round(e.NewValue);
        lblVade.Text = $"{vade} Ay";
    }

    // Hesapla butonuna tıklandığında validasyon ve kredi hesabı yapma
    private async void BtnHesapla_Clicked(object? sender, EventArgs e)
    {
        if (pckKrediTuru.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Uyarı", "Lütfen bir kredi türü seçiniz!", "Tamam");
            return;
        }

        string tutarMetin = entTutar.Text?.Replace(',', '.') ?? "";
        string faizMetin = entFaiz.Text?.Replace(',', '.') ?? "";

        if (!double.TryParse(tutarMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
        {
            await DisplayAlertAsync("Hata", "Lütfen 0'dan büyük geçerli bir kredi tutarı giriniz!", "Tamam");
            return;
        }

        if (!double.TryParse(faizMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) || oran <= 0)
        {
            await DisplayAlertAsync("Hata", "Lütfen 0'dan büyük geçerli bir faiz oranı giriniz!", "Tamam");
            return;
        }

        int vade = (int)Math.Round(sldVade.Value);

        double kkdf = 0;
        double bsmv = 0;
        string secilenTur = pckKrediTuru.SelectedItem.ToString()!;

        switch (secilenTur)
        {
            case "İhtiyaç Kredisi":
                kkdf = 0.15;
                bsmv = 0.10;
                break;
            case "Konut Kredisi":
                kkdf = 0;
                bsmv = 0;
                break;
            case "Taşıt Kredisi":
                kkdf = 0.15;
                bsmv = 0.05;
                break;
            case "Ticari Kredi":
                kkdf = 0;
                bsmv = 0.05;
                break;
        }

        double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100.0;
        double taksit = ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        lblAylikTaksit.Text = $"Aylık Taksit: {taksit:N2} ₺";
        lblToplamOdeme.Text = $"Toplam Ödeme: {toplamOdeme:N2} ₺";
        lblToplamFaiz.Text = $"Toplam Faiz: {toplamFaiz:N2} ₺";
    }
}