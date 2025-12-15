namespace Belepes
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
			Routing.RegisterRoute("Masodik", typeof(Masodik));
		}
    }
}
