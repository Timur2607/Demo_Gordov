using System;
using System.IO;
using System.Windows;

namespace Demo
{
    public partial class Product
    {
        public string Materials
        {
            get
            {
                string s = "Материалы: ";
                foreach (var PM in ProductMaterial)
                    s += PM.Material.Name + ", ";
                return s;
            }
        }

        public bool IsGreat => MinCost > 10000;

        public string ImageP
        {
            get
            {
                if(ImagePath != null)
                    return Path.GetFullPath(ImagePath);
                return null;
            }
            set
            {
                try
                {
                    string fileName = Path.GetFileName(value);
                    string destinationPath = Path.Combine(
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "product"), fileName);
                    File.Copy(value, destinationPath, true);
                    ImagePath = "/product/"+ fileName;
                }
                catch (Exception ex) { MessageBox.Show($"{ex}"); }
            }
        }

    }
}
