using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomasterskayaAppWinForms.Data;

public class Car
{
    public int CarId { get; set; }
    [ForeignKey(nameof(Client))]
    public int ClientId { get; set; }
    public Client Client { get; set; }
    public string Brand {  get; set; }
    public string Model { get; set; }
    public string Number { get; set; }
    public int YearOfManufacture { get; set; }
    public string Color { get; set; }
}
