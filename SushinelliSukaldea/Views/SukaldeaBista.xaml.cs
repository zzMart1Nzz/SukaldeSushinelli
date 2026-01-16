using SushinelliSukaldea.Controllers;
using SushinelliSukaldea.Models;
using SushinelliSukaldea.Services;
using System;
using System.Linq;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;

namespace SushinelliSukaldea.Views
{
    public partial class SukaldeaBista : UserControl
    {
        private readonly SukaldeaKontroladorea _kontroladorea;

        public SukaldeaBista()
        {
            InitializeComponent();

            var http = new HttpClient();
            var api = new SushinelliApi(http);

            _kontroladorea = new SukaldeaKontroladorea(api);
            DataContext = _kontroladorea;

            Loaded += SukaldeaBista_Loaded;
        }

        private async void SukaldeaBista_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await _kontroladorea.KargatuAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ezin izan da daturik kargatu.\n" + ex.Message,
                    "Errorea", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Prestatuta_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var aukeratuak = PlaterakList.SelectedItems
                    .Cast<SukaldekoPlatera>()
                    .ToList();

                var result = await _kontroladorea.PrestatuEginAsync(aukeratuak);

                if (!result.Ondo)
                {
                    MessageBox.Show(result.Mezu ?? "Errorea",
                        "Oharra", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBox.Show("Mezua iritsi zaio",
                    "Sushinelli", MessageBoxButton.OK, MessageBoxImage.Information);

                PlaterakList.SelectedItems.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errorea.\n" + ex.Message,
                    "Errorea", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
