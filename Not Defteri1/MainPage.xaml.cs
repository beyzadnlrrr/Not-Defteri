using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace Not_Defteri1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        string eskinot = Preferences.Get("sonNot", "");
        NoteEditor.Text = eskinot;
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            await button.ScaleTo(0.9, 100);
            await button.ScaleTo(1, 100);
        }

        string notum = NoteEditor.Text;
        Preferences.Set("sonNot", notum);

        await DisplayAlert("Bilgi", "Not Kaydedildi", "Tamam");
    }
}