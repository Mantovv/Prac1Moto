using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Prac1.FolderforModel;

namespace Prac1
{
    public partial class UserControlName : UserControl
    {
      

        public UserControlName()
        {
            InitializeComponent();
        }

        public void Fill(Table_Motorbike Motorbike)
        {
            labelIDData.Text = Motorbike.ID.ToString();
            labelModelData.Text = Motorbike.Model;
            labelBrandData.Text = Motorbike.Brand;
            labelPricedata.Text = Motorbike.Price.ToString();
            labelHorsepower.Text = Motorbike.Horsepower.ToString();
            labelMileageData.Text = Motorbike.Mileage.ToString();
            pictureBox2.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void UserControlName_Load(object sender, EventArgs e)
        {

        }
    }
}
