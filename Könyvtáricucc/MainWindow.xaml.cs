using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace Könyvtáricucc
{
	public partial class MainWindow : Window
	{
		string fajl = "olvasok.txt";
		List<Olvaso> olvasok = new List<Olvaso>();

		public MainWindow()
		{
			InitializeComponent();
			Betoltes();
		}

		private void Betoltes()
		{
			if (!File.Exists(fajl))
				return;

			foreach (var sor in File.ReadAllLines(fajl))
			{
				var olvaso = Olvaso.FromString(sor);
				olvasok.Add(olvaso);
				lbOlvasok.Items.Add(olvaso.Nev);
			}
		}

		private void btnMentes_Click(object sender, RoutedEventArgs e)
		{
			// Életkor ellenőrzés
			if (!int.TryParse(tbEletkor.Text, out int eletkor))
			{
				tbVisszajelzes.Text = "Hibás életkor!";
				tbVisszajelzes.Foreground = System.Windows.Media.Brushes.Red;
				return;
			}

			// Adatok összegyűjtése
			var olvaso = new Olvaso
			{
				Nev = tbNev.Text,
				Eletkor = eletkor,
				Mufaj = (cbMufaj.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString(),
				Hirlevel = chHirlevel.IsChecked == true,
				Sms = chSms.IsChecked == true,
				Tagsag = rbNormal.IsChecked == true ? "Normál" :
						 rbDiak.IsChecked == true ? "Diák" :
						 rbNyugdijas.IsChecked == true ? "Nyugdíjas" : "Nincs kiválasztva"
			};

			// Mentés fájlba
			File.AppendAllText(fajl, olvaso + Environment.NewLine);

			// Listához hozzáadás
			olvasok.Add(olvaso);
			lbOlvasok.Items.Add(olvaso.Nev);

			// Visszajelzés
			tbVisszajelzes.Text = "Regisztráció sikeres!";
			tbVisszajelzes.Foreground = System.Windows.Media.Brushes.Green;

			// Mezők ürítése
			tbNev.Text = "";
			tbEletkor.Text = "";
			cbMufaj.SelectedIndex = -1;
			chHirlevel.IsChecked = false;
			chSms.IsChecked = false;
			rbNormal.IsChecked = rbDiak.IsChecked = rbNyugdijas.IsChecked = false;
		}
	}

	internal class Olvaso
	{
		public object Nev { get; internal set; }
		public int Eletkor { get; internal set; }
		public string? Mufaj { get; internal set; }
		public bool Hirlevel { get; internal set; }
		public bool Sms { get; internal set; }
		public string Tagsag { get; internal set; }

		internal static Olvaso FromString(string sor)
		{
			throw new NotImplementedException();
		}
	}
}
