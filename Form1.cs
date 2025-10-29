using Assignment10._3.Models;
using Assignment10._3.Services;

namespace Assignment10._3
{
    public partial class Form1 : Form
    {
        CRUD crud = new CRUD();
        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = crud.GetAllCars();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(vinBox.Text) && !string.IsNullOrEmpty(yearBox.Text) && !string.IsNullOrEmpty(makeBox.Text) && !string.IsNullOrEmpty(modelBox.Text) && !string.IsNullOrEmpty(priceBox.Text))
            {
                Car car = new Car()
                {
                    VIN = int.Parse(vinBox.Text),
                    Year = int.Parse(yearBox.Text),
                    Make = makeBox.Text,
                    Model = modelBox.Text,
                    Price = int.Parse(priceBox.Text)
                };
                crud.AddCar(car);
                dataGridView1.DataSource = crud.GetAllCars();
                MessageBox.Show("Car added successfully");
                ClearFields();

            }
            else
            {
                MessageBox.Show("Please fill all fields");
            }

        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            var id = dataGridView1.CurrentRow.Cells["VIN"].Value;
            int carId = (int)id;
            crud.DeleteCar(carId);
            dataGridView1.DataSource = crud.GetAllCars();
            ClearFields();

        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(vinBox.Text) && !string.IsNullOrEmpty(yearBox.Text) && !string.IsNullOrEmpty(makeBox.Text) && !string.IsNullOrEmpty(modelBox.Text) && !string.IsNullOrEmpty(priceBox.Text))
            {
                var id = int.Parse(vinBox.Text);
                var carToUpdate = crud.GetCarByVIN(id);
                carToUpdate.VIN = int.Parse(vinBox.Text);
                carToUpdate.Year = int.Parse(yearBox.Text);
                carToUpdate.Make = makeBox.Text;
                carToUpdate.Model = modelBox.Text;
                carToUpdate.Price = int.Parse(priceBox.Text);
                dataGridView1.DataSource = crud.GetAllCars();
                MessageBox.Show("Car updated successfully");
                ClearFields();

            }
            else
            {
                MessageBox.Show("Please fill all fields");
            }
        }

        public void ClearFields()
        {
            vinBox.Clear();
            yearBox.Clear();
            makeBox.Clear();
            priceBox.Clear();
            modelBox.Clear();
        }
    }
}
