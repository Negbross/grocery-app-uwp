using System.ComponentModel;

namespace grocery_app.Viewmodels
{
    public class LoginViewModel: INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public required string Identifier
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(Identifier);
            } 
        }
        public required string Password { 
            get;
            set
            {
                OnPropertyChanged(Password);
            } 
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
