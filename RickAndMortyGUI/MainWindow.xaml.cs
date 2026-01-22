using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RickAndMortyGUI
{
    class RickAndMorty
    {
        public string Name { get; set; }
        public string Species { get; set; }

        public bool Alive { get; set; }
        public string Gender { get; set; }
        public string Img { get; set; }

        public RickAndMorty(string sor) 
        
        {
            string[] temp = sor.Split(';');
            Name = temp[0];
            Species = temp[1];
            Alive = Convert.ToBoolean(temp[2]);
            Gender = temp[3];
            Img = temp[4];
        }

    }
    public partial class MainWindow : Window
    {
        List<RickAndMorty> Szereplok = new List<RickAndMorty>();
        string fileName = "";
        public MainWindow()
        {
            InitializeComponent();
            szereplok_betoltese();
        }

        public void szereplok_betoltese()
        {
            foreach (var sor in File.ReadAllLines("RickAndMorty.txt").Skip(1))
            {
                RickAndMorty sz = new RickAndMorty(sor);
                Szereplok.Add(sz);
            }
            foreach(var sz in Szereplok)
            {
                SzereplokLB.Items.Add(sz.Name);
            }
            szereploAdatok(Szereplok.Last().Name);
        }

        public void szereploAdatok(string selected)
        {
            foreach (var sz in Szereplok)
            {
                if (sz.Name == selected)
                {
                    NameTB.Text = sz.Name;
                    NameTB.IsEnabled = false;
                    SpeciesTB.Text = sz.Species;
                    SpeciesTB.IsEnabled = false;
                    AliveCB.IsChecked = sz.Alive;
                    AliveCB.IsEnabled = false;
                    MaleRB.IsEnabled = false;
                    FemaleRB.IsEnabled = false;
                    if (sz.Gender == "Male")
                    {
                        MaleRB.IsChecked = true;
                    }
                    else
                    {
                        FemaleRB.IsChecked = true;
                    }
                    string imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", sz.Img + ".jpeg");
                    Kep(imagePath);
                }
            }
        }

        private void Kep(string imagePath)
        {
            if (File.Exists(imagePath))
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.EndInit();
                Image.Source = bitmap;
            }
        }

        private void SzereplokLB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selected = (string)SzereplokLB.SelectedItem;
            //NameTB.Text = selected;
            szereploAdatok(selected);
           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NameTB.IsEnabled = true;
            NameTB.Text = "Ide a nevet kérem";
            SpeciesTB.IsEnabled = true;
            SpeciesTB.Text = "Ide a fajt kérem";
            AliveCB.IsEnabled = true;
            MaleRB.IsEnabled = true;
            FemaleRB.IsEnabled = true;

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Képfájlok|*.jpg;*.jpeg;*.png;*.bmp|Minden fájl|*.*";
            string selectedImagePath = ""; //eredeti útvonal
            string savedImagePath = ""; // ide másoljuk
            
            if(openFileDialog.ShowDialog() == true)
            {
                selectedImagePath = openFileDialog.FileName;
                string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                fileName = System.IO.Path.GetFileName(selectedImagePath);
                savedImagePath = System.IO.Path.Combine(imagesFolder, fileName);
                File.Copy(selectedImagePath, savedImagePath, true);
                Kep(savedImagePath);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string N = NameTB.Text;
            string F = SpeciesTB.Text;
            bool A = (bool)AliveCB.IsChecked;
            string G;
            if ((bool)MaleRB.IsChecked)
            {
                G = "Male";
            }
            else
            {
                G = "Female";
            }
            string FN = fileName.Replace(".jpeg", "");
            SzereplokLB.Items.Add(N);
            RickAndMorty newCharacter = new RickAndMorty(
                $"{N};{F};{A};{G};{FN}"
                );
            File.AppendAllText("RickAndMorty.txt",
                $"{N};{F};{A};{G};{FN}"
                );
        }
    }
}