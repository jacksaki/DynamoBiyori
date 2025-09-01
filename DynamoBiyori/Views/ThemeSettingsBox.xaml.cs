using DynamoBiyori.ViewModels;

namespace DynamoBiyori.Views
{
    public partial class ThemeSettingsBox
    {
        public ThemeSettingsBox()
        {
            InitializeComponent();
            DataContext = App.GetService<ThemeSettingsViewModel>();
        }
    }
}
