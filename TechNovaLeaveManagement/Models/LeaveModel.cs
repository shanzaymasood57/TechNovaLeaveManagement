using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class LeaveModel
{
    [Key]
    public int LeaveId { get; set; }

    [ForeignKey("Employee")]
    public int EmployeeId { get; set; }

    public string LeaveType { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    public string Reason { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public EmployeeModel Employee { get; set; }
}
