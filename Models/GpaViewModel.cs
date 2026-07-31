using System.Collections.Generic;

namespace PractiseWebsite.Models
{
    public class SubjectItem
    {
        public string SubjectName { get; set; }
        public string Grade { get; set; }
        public double CreditHours { get; set; }
    }

    public class GpaViewModel
    {
        public List<SubjectItem> Subjects { get; set; } = new List<SubjectItem>();
        public double? CalculatedGPA { get; set; }
    }
}