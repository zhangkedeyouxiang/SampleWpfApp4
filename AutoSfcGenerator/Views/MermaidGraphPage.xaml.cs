using Microsoft.Web.WebView2.Core;
using AutoSfcGenerator.ViewModels;
using AutoSfcGenerator.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace AutoSfcGenerator.Views
{
 /// <summary>
 /// Interaction logic for MermaidGraphPage.xaml
 /// </summary>
 public partial class MermaidGraphPage : Page
 {
  // 保存对 ViewModel 的引用
  private readonly MermaidGraphViewModel _viewModel;
  public MermaidGraphPage(MermaidGraphViewModel viewModel)
  {
   InitializeComponent();
   _viewModel = viewModel; // keep reference
   DataContext = viewModel;

  }
 }
}
