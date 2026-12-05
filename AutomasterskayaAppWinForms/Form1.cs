using AutomasterskayaAppWinForms.Data;
using Microsoft.Extensions.Configuration;

namespace AutomasterskayaAppWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            serviceCrud();
            employeeCrud();
            clientCrud();
            carCrud();
            serviceorderCrud();
            var clients = new List<Client>()
            {
                new Client
                {
                    LastName = "Фирсов",
                    FirstName = "Николай",
                    MidName = "Анатольевич",
                    Telephone = "89067542075"
                },
                new Client
                {
                    LastName = "Коленко",
                    FirstName = "Василий",
                    MidName = "Кириллович",
                    Telephone = "89227658347"
                }
            };
            dataGridViewClient.DataSource = clients;
        }
        public void serviceCrud()
        {
            using (var context = new AutoWorkshop())
            {
                var service = new Service
                {
                    ServiceId = 5,
                    Name = "Замена тормозных дисков",
                    Description = "Замена старых тормозных дисков на новые",
                    Price = 6500
                };
                context.Services.Add(service);
                context.SaveChanges();
            }
            using (var context = new AutoWorkshop())
            {
                var service = context.Services.ToList();
                foreach (var s in service)
                {
                    Console.WriteLine(s.ServiceId);
                    Console.WriteLine(s.Name);
                    Console.WriteLine(s.Description);
                    Console.WriteLine(s.Price);
                }
            }
            using (var context = new AutoWorkshop())
            {
                var service = context.Services.FirstOrDefault();
                if (service != null)
                {
                    service.Price = 7000;
                    context.SaveChanges();
                }
            }
            //using (var context = new AutoWorkshop())
            //{
            //    var service = context.Services.FirstOrDefault();
            //    if (service != null)
            //    {
            //        context.Services.Remove(service);
            //        context.SaveChanges();
            //    }
            //}
        }
        public void employeeCrud()
        {
            using (var context = new AutoWorkshop())
            {
                var employee = new Employee
                {
                    EmployeeId = 5,
                    LastName = "Сайков",
                    FirstName = "Валентин",
                    MidName = "Николаевич",
                    JobTitle = "Шиномонтажник",
                    Telephone = "89066542030"
                };
                context.Employees.Add(employee);
                context.SaveChanges();
            }
            using (var context = new AutoWorkshop())
            {
                var employee = context.Employees.ToList();
                foreach (var s in employee)
                {
                    Console.WriteLine(s.EmployeeId);
                    Console.WriteLine(s.LastName);
                    Console.WriteLine(s.FirstName);
                    Console.WriteLine(s.MidName);
                    Console.WriteLine(s.JobTitle);
                    Console.WriteLine(s.Telephone);
                }
            }
            using (var context = new AutoWorkshop())
            {
                var employee = context.Employees.FirstOrDefault();
                if (employee != null)
                {
                    employee.FirstName = "Дмитрий";
                    context.SaveChanges();
                }
            }
            //using (var context = new AutoWorkshop())
            //{
            //    var employee = context.Employees.FirstOrDefault();
            //    if (employee != null)
            //    {
            //        context.Employees.Remove(employee);
            //        context.SaveChanges();
            //    }
            //}

        }
        public void clientCrud()
        {
            using (var context = new AutoWorkshop())
            {
                var client = new Client
                {
                    Id = 5,
                    LastName = "Вернов",
                    FirstName = "Александр",
                    MidName = "Петрович",
                    Telephone = "89227564312"
                };
                context.Clients.Add(client);
                context.SaveChanges();
            }
            using (var context = new AutoWorkshop())
            {
                var client = context.Clients.ToList();
                foreach (var s in client)
                {
                    Console.WriteLine(s.Id);
                    Console.WriteLine(s.LastName);
                    Console.WriteLine(s.FirstName);
                    Console.WriteLine(s.MidName);
                    Console.WriteLine(s.Telephone);
                }
            }
            using (var context = new AutoWorkshop())
            {
                var client = context.Clients.FirstOrDefault();
                if (client != null)
                {
                    client.LastName = "Колыбов";
                    context.SaveChanges();
                }
            }
            //using (var context = new AutoWorkshop())
            //{
            //    var client = context.Clients.FirstOrDefault();
            //    if (client != null)
            //    {
            //        context.Clients.Remove(client);
            //        context.SaveChanges();
            //    }
            //}
        }
        public void carCrud()
        {
            using (var context = new AutoWorkshop())
            {
                var car = new Car
                {
                    CarId = 5,
                    ClientId = 5,
                    Brand = "Mazda",
                    Model = "RX7",
                    Number = "К666ОН",
                    YearOfManufacture = 2017,
                    Color = "Черный",
                };
                context.Cars.Add(car);
                context.SaveChanges();
            }
            using (var context = new AutoWorkshop())
            {
                var car = context.Cars.ToList();
                foreach (var s in car)
                {
                    Console.WriteLine(s.CarId);
                    Console.WriteLine(s.ClientId);
                    Console.WriteLine(s.Brand);
                    Console.WriteLine(s.Model);
                    Console.WriteLine(s.Number);
                    Console.WriteLine(s.YearOfManufacture);
                    Console.WriteLine(s.Color);
                }
            }
            using (var context = new AutoWorkshop())
            {
                var car = context.Cars.FirstOrDefault();
                if (car != null)
                {
                    car.Color = "Синий";
                    context.SaveChanges();
                }
            }
            //using (var context = new AutoWorkshop())
            //{
            //    var car = context.Cars.FirstOrDefault();
            //    if (car != null)
            //    {
            //        context.Cars.Remove(car);
            //        context.SaveChanges();
            //    }
            //}
        }
        public void serviceorderCrud()
        {
            using (var context = new AutoWorkshop())
            {
                var serviceorder = new ServiceOrder
                {
                    OrderId = 5,
                    CarId = 5,
                    ServiceId = 5,
                    EmployeeId = 5,
                    Completiondate = "26.12.2022",
                    CostOfWork = "6500"
                };
                context.ServiceOrders.Add(serviceorder);
                context.SaveChanges();
            }
            using (var context = new AutoWorkshop())
            {
                var serviceorder = context.ServiceOrders.ToList();
                foreach (var s in serviceorder)
                {
                    Console.WriteLine(s.OrderId);
                    Console.WriteLine(s.CarId);
                    Console.WriteLine(s.ServiceId);
                    Console.WriteLine(s.EmployeeId);
                    Console.WriteLine(s.Completiondate);
                    Console.WriteLine(s.CostOfWork);
                }
            }
            using (var context = new AutoWorkshop())
            {
                var serviceorder = context.ServiceOrders.FirstOrDefault();
                if (serviceorder != null)
                {
                    serviceorder.CostOfWork = "7000";
                    context.SaveChanges();
                }
            }
            //using (var context = new AutoWorkshop())
            //{
            //    var serviceorder = context.ServiceOrders.FirstOrDefault();
            //    if (serviceorder != null)
            //    {
            //        context.ServiceOrders.Remove(serviceorder);
            //        context.SaveChanges();
            //    }
            //}
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormAbout();
            form.Show();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var form = new FormClientAdd();
            form.Show();
        }
    }
}