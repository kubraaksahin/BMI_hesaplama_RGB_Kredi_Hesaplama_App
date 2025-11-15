namespace MauiApp1_odev2;

public partial class renkSecici : ContentPage
{
	public renkSecici()
	{
		InitializeComponent();
        UpdateBackgroundColor();
    }


    private void OnColorChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateBackgroundColor();
    }

    private void UpdateBackgroundColor()
    {
        int r = (int)slRed.Value;
        int g = (int)slGreen.Value;
        int b = (int)slBlue.Value;

        string hexColor = $"#{r:X2}{g:X2}{b:X2}";
        ColorCodeLabel.Text = hexColor;

        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        string renk_kodu = ColorCodeLabel.Text;
        await Clipboard.SetTextAsync(renk_kodu);
        await DisplayAlert("Kopyalandý", $"Renk kodu: {renk_kodu}", "OK");
    }


    private void OnRandomClicked(object sender, EventArgs e)
    {
        Random rnd = new Random();
        slRed.Value = rnd.Next(0, 256);
        slGreen.Value = rnd.Next(0, 256);
        slBlue.Value = rnd.Next(0, 256);

        UpdateBackgroundColor();
    }


}