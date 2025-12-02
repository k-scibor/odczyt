//1. Plik może nie istnieć/być pusty/użytkownik może nie mieć do niego dostępu
//2. Jeśli dane są ważne i nie da się ich łatwo odzyskać, przechowywanie ich w cache jest niebezpieczne 
// - mogą zostać usunięte
//3.:
using Microsoft.Maui.Storage;
using System.Text;
namespace odczytP1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        public async void Zapisz(object sender, EventArgs e)
        {

            string filePath = Path.Combine(FileSystem.AppDataDirectory, "moja_notatka.txt");
            string content = notatka.Text;
            try
            {
                
                await File.WriteAllTextAsync(filePath, content);
                komunikat.Text = "Udało się zapisać do pliku";
                //return true;
            }

            catch (FileNotFoundException)
            {
                komunikat.Text = "Plik nie istnieje";
                //return false;
            }

            catch (Exception ex)
            {
                komunikat.Text = "Coś poszło nie tak";
                //return false;
            }
        }
    }

}