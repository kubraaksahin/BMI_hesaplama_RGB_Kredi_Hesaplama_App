namespace MauiApp1_odev2;

public partial class vucut_indeksi : ContentPage
{
	public vucut_indeksi()
	{
		InitializeComponent();
	}


    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        double boyCm = slboy.Value;
        double kilo = slkilo.Value;

        double boyMetre = boyCm / 100.0;
        double bmi = kilo / (boyMetre * boyMetre);


        string kategori;
        if (bmi < 16)
            kategori = "Ýleri Düzeyde Zayýf";
        else if (bmi < 17)
            kategori = "Orta Düzeyde Zayýf";
        else if (bmi < 18.5)
            kategori = "Hafif Düzeyde Zayýf";
        else if (bmi < 25)
            kategori = "Normal Kilolu";
        else if (bmi < 30)
            kategori = "Hafif Þiþman / Fazla Kilolu";
        else if (bmi < 35)
            kategori = "1. Derecede Obez";
        else if (bmi < 40)
            kategori = "2. Derecede Obez";
        else
            kategori = "3. Derecede Obez / Morbid Obez";

        ResultLabel.Text = $"BMI: {bmi:F1} ({kategori})";

    }

}