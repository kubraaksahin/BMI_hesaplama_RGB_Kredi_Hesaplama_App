namespace MauiApp1_odev2;

public partial class kredi_hesaplama : ContentPage
{
	public kredi_hesaplama()
	{
		InitializeComponent();
	}

    // hesaplama butonunun eventi
    private async void hesaplaClicked(object sender, EventArgs e)
    {
        // Girdi doğrulamaları
        if (!double.TryParse(EntryTutar?.Text, out var principal) || principal <= 0)
        {
            await DisplayAlert("Hata", "Lütfen geçerli bir tutar girin.", "Tamam");
            return;
        }

        // oranı kontrol et
        if (!double.TryParse(EntryOran?.Text, out var oran) || oran < 0)
        {
            await DisplayAlert("Hata", "Lütfen geçerli bir aylık oran girin (örn. 2.5).", "Tamam");
            return;
        }


        // Slider'dan vade al
        var vade = (int)EntryVade.Value;
        if (vade <= 0)
        {
            await DisplayAlert("Hata", "Lütfen geçerli bir vade (ay) seçin.", "Tamam");
            return;
        }

        // kategori seç
        if (CategoryPicker?.SelectedItem == null)
        {
            await DisplayAlert("Hata", "Lütfen kredi türünü seçin (İhtiyaç/Konut/Taşıt/Ticari).", "Tamam");
            return;
        }

        // KKDF / BSMV oranlarını kategoriye göre ayarla
        var kategori = CategoryPicker.SelectedItem.ToString();
        double kkdfPercent = 0.0; // örn 0.15 => %15
        double bsmvPercent = 0.0;

        switch (kategori)
        {
            case "İhtiyaç":
                kkdfPercent = 0.15;
                bsmvPercent = 0.10;
                break;
            case "Konut":
                kkdfPercent = 0.0;
                bsmvPercent = 0.0;
                break;
            case "Taşıt":
                kkdfPercent = 0.15;
                bsmvPercent = 0.05;
                break;
            case "Ticari":
                kkdfPercent = 0.0;
                bsmvPercent = 0.05;
                break;
            default:
                kkdfPercent = 0.0;
                bsmvPercent = 0.0;
                break;
        }

        
        // brutFaiz = ((Oran + (Oran * BSMV) + (Oran * KKDF)) / 100);
        // taksit = (( (1+brutFaiz)^Vade * brutFaiz ) / ( (1+brutFaiz)^Vade - 1 )) * Tutar
        double brutFaiz = ((oran + (oran * bsmvPercent) + (oran * kkdfPercent)) / 100.0);

        double monthlyPayment;
        if (Math.Abs(brutFaiz) < 1e-12) // faiz 0 ise bölme hatası olmasın
        {
            monthlyPayment = principal / vade;
        }
        else
        {
            var pow = Math.Pow(1.0 + brutFaiz, vade);
            monthlyPayment = (pow * brutFaiz / (pow - 1.0)) * principal;
        }

        double totalPayment = monthlyPayment * vade;
        double totalInterest = totalPayment - principal;

        // Sonuçları göster (Label'lara yazdır)
        MonthlyPaymentLabel.Text = $"Aylık Taksit: {monthlyPayment:F2} ₺";
        TotalPaymentLabel.Text = $"Toplam Ödeme: {totalPayment:F2} ₺";
        InterestLabel.Text = $"Toplam Faiz: {totalInterest:F2} ₺ (KKDF: %{kkdfPercent * 100}, BSMV: %{bsmvPercent * 100})";
    
}
}