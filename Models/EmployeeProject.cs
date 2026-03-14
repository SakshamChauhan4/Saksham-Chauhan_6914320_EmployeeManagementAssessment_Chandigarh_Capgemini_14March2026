namespace EmployeeProjectMgmt.Models
{
    /// <summary>
    /// Join entity for the many-to-many relationship between Employee and Project.
    /// Includes the extra field AssignedDate.
    /// </summary>
    public class EmployeeProject
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public DateTime AssignedDate { get; set; }
    }
}
