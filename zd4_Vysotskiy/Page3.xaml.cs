using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd4_Vysotskiy
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Page3 :ContentPage
    {
        public Page3()
        {
            
            InitializeComponent();
            surnameEntry.TextChanged += (s, e) => HideError();

        }

        private void HideError()
        {
            errorLabel.IsVisible = false;
            errorLabel.Text = "";
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorLabel.IsVisible = true;
        }

        private void OnSignInClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(surnameEntry.Text))
            {
                ShowError("Пожалуйста, введите вашу фамилию!");
                return;
            }

            if (surnameEntry.Text.Trim().Length < 2)
            {
                ShowError("Фамилия должна содержать минимум 2 символа!");
                return;
            }

            string surname = surnameEntry.Text.Trim();
            foreach (char c in surname)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-')
                {
                    ShowError("Фамилия должна содержать только буквы, пробелы и дефис!");
                    return;
                }
            }


            MainTabPage.Surname = surname;

            var mainPage = new MainTabPage();

            Application.Current.MainPage = mainPage;
        }
    }
}
