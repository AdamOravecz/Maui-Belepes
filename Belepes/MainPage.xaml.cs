namespace Belepes
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Login_Clicked(object sender, EventArgs e)
        {
            if (Name.Text == "Adam" && Password.Text == "1234")
            {
                await Shell.Current.GoToAsync($"Masodik?userName={Name.Text}");
            }
			else if (Name.Text == "Bodi" && Password.Text == "alma")
			{
				await Shell.Current.GoToAsync($"Masodik?userName={Name.Text}");
			}
			else if (Name.Text == "Martin" && Password.Text == "asd")
			{
				await Shell.Current.GoToAsync($"Masodik?userName={Name.Text}");
			}
            else
            {
                DisplayAlert("Sikertelen", "Hibás", "Mégse");
            }
		}
	}
}
