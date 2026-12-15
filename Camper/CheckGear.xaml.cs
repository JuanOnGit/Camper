using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Camper.Context;
using Camper.Models;

namespace Camper
{
    /// <summary>
    /// Interaction logic for CheckGear.xaml
    /// </summary>
    public partial class CheckGear : Page
    {
        private ObservableCollection<Gear> gear;

        public CheckGear()
        {
            InitializeComponent();

            LoadGear();

        }

        private void LoadGear()
        {
            using (var db = new CamperDbContext())
            {
                gear = new ObservableCollection<Gear>(db.Gear.ToList());
            }

            gearGrid.ItemsSource = gear;
        }

        private void GearGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            if (e.Row.Item is Gear item && item.Id != 0)
                e.Cancel = true;
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (!gearGrid.CommitEdit(DataGridEditingUnit.Cell, true) ||
                !gearGrid.CommitEdit(DataGridEditingUnit.Row, true))
                return;

            var newItems = gear.Where(item => item.Id == 0).ToList();
            if (newItems.Any(item => string.IsNullOrWhiteSpace(item.GearName)))
            {
                MessageBox.Show("Enter a name for each new gear item.");
                return;
            }

            using (var db = new CamperDbContext())
            {
                foreach (var item in newItems)
                    SaveGear(db, item);

                db.SaveChanges();
            }

            gearGrid.Items.Refresh();
        }

        private static void SaveGear(CamperDbContext db, Gear item)
        {
            db.Gear.Add(item);
        }
    }
}
