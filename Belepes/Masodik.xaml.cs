namespace Belepes;

[QueryProperty("UserName","userName")]
public partial class Masodik : ContentPage
{
	public string UserName { get; set; }
	public Masodik()
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
	{
		base.OnAppearing();
		ShowName.Text = $"Hello {UserName}";
	}
}