namespace EX06.ViewModels;

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void onPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private string _textoDigitado = string.Empty;

    public string TextoDigitado
    {
        get => _textoDigitado;
        set
        {
            if (_textoDigitado != value)
            {
                _textoDigitado = value;
                onPropertyChanged();
            }
        }
    }

    public ICommand SalvarCommand { get; }

    public MainViewModel()
    {
        SalvarCommand = new Command(ExecutarSalvar);
        TextoDigitado = Preferences.Get("TextoDigitado", "");
    }

    private void ExecutarSalvar()
    {
        Preferences.Set("TextoDigitado", TextoDigitado);

        Shell.Current.DisplayAlert("Sucesso", "Texto salvo com sucesso!", "OK");
    }

}