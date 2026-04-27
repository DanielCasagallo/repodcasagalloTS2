using Windows.Data.Xml.Dom;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace dcasagalloTS2.Views;

public partial class vPrincipal : ContentPage
{
	public vPrincipal()
	{
		InitializeComponent();
	}

    private async void btnenviar_Clicked(object sender, EventArgs e)
    {
        if (pEstudiates.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Error", "Elige un estudiante.", "Cerrar");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtSeguimiento1.Text) ||
            string.IsNullOrWhiteSpace(txtExamen1.Text) ||
            string.IsNullOrWhiteSpace(txtSeguimiento2.Text) ||
            string.IsNullOrWhiteSpace(txtExamen2.Text))
        {
            await DisplayAlertAsync("Error", "Debe completar todos los campos.", "Cerrar");
            return;
        }

        if (!decimal.TryParse(txtSeguimiento1.Text, out decimal seguimiento1) ||
            !decimal.TryParse(txtExamen1.Text, out decimal examen1) ||
            !decimal.TryParse(txtSeguimiento2.Text, out decimal seguimiento2) ||
            !decimal.TryParse(txtExamen2.Text, out decimal examen2))
        {
            await DisplayAlertAsync("Error", "Todos los valores deben ser numéricos.", "Cerrar");
            return;
        }

        if (seguimiento1 < 0 || seguimiento1 > 10 ||
            examen1 < 0 || examen1 > 10 ||
            seguimiento2 < 0 || seguimiento2 > 10 ||
            examen2 < 0 || examen2 > 10)
        {
            await DisplayAlertAsync("Error", "Las notas deben estar entre 0 y 10.", "Cerrar");
            return;
        }

        decimal parcial1 = (seguimiento1 * 0.3m) + (examen1 * 0.2m);
        decimal parcial2 = (seguimiento2 * 0.3m) + (examen2 * 0.2m);
        decimal notaFinal = parcial1 + parcial2;

        string estudiante = pEstudiates.Items[pEstudiates.SelectedIndex];
        string fecha = dpFecha.Date.ToString();

        string estado;

        if (notaFinal >= 7)
        {
            estado = "Aprobado";
        }
        else if (notaFinal >= 5 && notaFinal <= 6.9m)
        {
            estado = "Complementario";
        }
        else
        {
            estado = "Reprobado";
        }

        string mensaje = "Nombre: " + estudiante +
                         "\nFecha: " + fecha +
                         "\nNota Parcial 1: " + parcial1.ToString("0.00") +
                         "\nNota Parcial 2: " + parcial2.ToString("0.00") +
                         "\nNota Final: " + notaFinal.ToString("0.00") +
                         "\nEstado: " + estado;

        await DisplayAlertAsync("Calificaciones", mensaje, "Cerrar");
    }
}