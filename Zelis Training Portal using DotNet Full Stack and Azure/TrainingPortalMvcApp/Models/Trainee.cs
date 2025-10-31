namespace TrainingPortalMvcApp.Models
{
    public class Trainee
    {
        public int TrainingId { get; set; }
        public int EmpId { get; set; }
        public string Status { get; set; }
        public Training Training { get; set; }
        public Employee Employee { get; set; }


    }
}
