namespace CRMBackend.DTOs
{
    public class DepartmentDTO
    {
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DepartmentNo { get; set; }
        public string DepartmentType { get; set; }
        public Guid? ParentDepartmentId { get; set; }
        public string DepartmentIdentification { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string ModifyAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
