namespace jescobarT1.Views;

public partial class Formulario : ContentPage
{
    public Formulario()
    {
        InitializeComponent();
    }
    private void OnOnlyNumbers(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;
        if (entry == null) return;

        string newText = string.Empty;
        foreach (char c in e.NewTextValue)
        {
            if (char.IsDigit(c))
                newText += c;
        }

        if (entry.Text != newText)
            entry.Text = newText;
    }

    private void OnOnlyLetters(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;
        if (entry == null) return;

        string newText = string.Empty;
        foreach (char c in e.NewTextValue)
        {
            if (char.IsLetter(c) || char.IsWhiteSpace(c))
                newText += c;
        }

        if (entry.Text != newText)
            entry.Text = newText;
    }



    private void btnGuardar_Clicked(object sender, EventArgs e)
    {
        if (entryCorreo.Text != entryCorreoConfirmacion.Text)
        {
            DisplayAlert("Error", "Los correos no coinciden.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryIdentificacion.Text) ||
            string.IsNullOrWhiteSpace(entryNombre.Text) ||
            string.IsNullOrWhiteSpace(entryApellido.Text) ||
            string.IsNullOrWhiteSpace(entryTelefono.Text) ||
            pickerCarrera.SelectedItem == null ||
            pickerModalidad.SelectedItem == null ||
            pickerCampus.SelectedItem == null)
        {
            DisplayAlert("Advertencia", "Por favor complete todos los campos.", "OK");
            return;
        }

        string info = $"Identificación: {entryIdentificacion.Text}\n" +
                      $"Nombre: {entryNombre.Text}\n" +
                      $"Apellido: {entryApellido.Text}\n" +
                      $"Teléfono: {entryTelefono.Text}\n" +
                      $"Correo: {entryCorreo.Text}\n" +
                      $"Carrera: {pickerCarrera.SelectedItem}\n" +
                      $"Modalidad: {pickerModalidad.SelectedItem}\n" +
                      $"Campus: {pickerCampus.SelectedItem}\n";

        string filePath = Path.Combine(FileSystem.AppDataDirectory, "registro_estudiante.txt");
        File.WriteAllText(filePath, info);

        DisplayAlert("Registro Exitoso", $"{info}\n\nArchivo guardado en:\n{filePath}", "OK");


    }
}