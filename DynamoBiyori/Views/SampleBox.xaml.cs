using System.Windows.Controls;
using DynamoBiyori.ViewModels;

namespace DynamoBiyori.Views
{
    /// <summary>
    /// SampleBox.xaml の相互作用ロジック
    /// </summary>
    public partial class SampleBox : UserControl
    {
        public SampleBox()
        {
            InitializeComponent();
            this.DataContext = App.GetService<SampleBoxViewModel>();
        }
    }
}
