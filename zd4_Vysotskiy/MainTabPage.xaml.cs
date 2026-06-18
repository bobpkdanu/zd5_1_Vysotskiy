using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.StyleSheets;
using static Xamarin.Forms.Device;

namespace zd4_Vysotskiy
{
    public partial class MainTabPage : TabbedPage
    {
        //public static string Surname { get; set; }
        public MainTabPage()
        {
            InitializeComponent();
            //if (!string.IsNullOrEmpty(Surname))
            //{
            //    this.Title = $"Добро пожаловать, {Surname}";
            //}
        }
    }
}
