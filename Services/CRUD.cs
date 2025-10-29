using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment10._3.Models;
using Assignment10._3.Data;

namespace Assignment10._3.Services
{
    public class CRUD
    {
        public void AddCar(Car car)
        {
            Records.context.Cars.Add(car);// temporary add to context
            Records.context.SaveChanges();// commit to db
        }
        public List<Car> GetAllCars()
        {
            return Records.context.Cars.ToList();
        }

        public Car GetCarByVIN(int vin)
        {
            return Records.context.Cars.Find(vin);
        }
        public void DeleteCar(int vin)
        {
            Car car = Records.context.Cars.Find(vin);
            if (car != null)
            {
                Records.context.Cars.Remove(car);
                Records.context.SaveChanges();
            }
        }
        public void UpdateEmployee(int vin, Car car)
        {
            Car existingCar = Records.context.Cars.Find(vin);
            if (existingCar != null)
            {
                existingCar.VIN = car.VIN;
                existingCar.Make = car.Make;
                existingCar.Model = car.Model;
                existingCar.Year = car.Year;
                existingCar.Price = car.Price;
                Records.context.SaveChanges();
            }
        }
    }
}


