using DynamoBiyori.ViewModels;

namespace DynamoBiyori.Views
{
    public partial class ColorToolBox
    {
        public ColorToolBox()
        {
            InitializeComponent();
            this.DataContext = App.GetService<ColorToolBoxViewModel>();
        }
    }
}
