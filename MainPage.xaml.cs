namespace Examen;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private void BSaludarClicked (object sender, EventArgs e)
	{
	
		if (string.IsNullOrWhiteSpace(ENombre.Text))
    	{
        LRSaludo.Text = "Escribe tu nombre";
   		 }
    	else
    	{
        string nombre = ENombre.Text.Trim();
        LRSaludo.Text = "Hola, " + nombre;
    	}
	}

private void OnLimpiarClicked(object sender, EventArgs e)
{
    ENombre.Text = string.Empty;
    LRSaludo.Text = "Aquí aparecerá el saludo";
}

}
