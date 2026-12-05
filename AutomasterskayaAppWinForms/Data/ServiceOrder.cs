using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomasterskayaAppWinForms.Data;

public class ServiceOrder
{
    [Key]
    public int OrderId { get; set; }
    [ForeignKey(nameof(Car))]
    public int CarId { get; set; }
    public Car Car { get; set; }
    [ForeignKey(nameof(Service))]
    public int ServiceId { get; set; }
    public Service Service { get; set; }
    [ForeignKey(nameof(Employee))]
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }
    public string Completiondate { get; set; }
    public string CostOfWork { get; set; }
}
