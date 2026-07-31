using Microsoft.AspNetCore.Mvc;
using PractiseWebsite.Models;
using System.Linq;

namespace PractiseWebsite.Controllers
{
    public class GpaCalcController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new GpaViewModel();
            model.Subjects.Add(new SubjectItem());
            return View(model);
        }
       

        [HttpGet]
        public IActionResult Guide()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(GpaViewModel model, string action)
        {
            // 1. Handle "Add Subject"
            if (action == "add")
            {
                model.Subjects.Add(new SubjectItem());
                ModelState.Clear(); // Clears internal model state to allow new blank row
                return View(model);
            }

            // 2. Handle "Remove Subject" (action starts with "remove_")
            if (!string.IsNullOrEmpty(action) && action.StartsWith("remove_"))
            {
                int indexToRemove = int.Parse(action.Split('_')[1]);
                if (model.Subjects.Count > 1 && indexToRemove < model.Subjects.Count)
                {
                    model.Subjects.RemoveAt(indexToRemove);
                }
                ModelState.Clear();
                return View(model);
            }

            // 3. Handle "Calculate GPA"
            if (action == "calculate")
            {
                if (model.Subjects != null && model.Subjects.Any())
                {
                    double totalPoints = 0;
                    double totalCredits = 0;

                    foreach (var subject in model.Subjects)
                    {
                        double gradePoint = GetGrade(subject.Grade);
                        totalPoints += gradePoint * subject.CreditHours;
                        totalCredits += subject.CreditHours;
                    }

                    if (totalCredits > 0)
                    {
                        model.CalculatedGPA = totalPoints / totalCredits;
                        ViewBag.GPA = $"Your Calculated GPA is: {model.CalculatedGPA:F2}";
                    }
                    else
                    {
                        ViewBag.GPA = "Total credit hours must be greater than 0.";
                    }
                }
            }

            return View(model);
        }
        private double GetGrade(string ch)
        {
            switch (ch)
            {
                case "A+":
                    {
                        return 4.0;
                    }
                case "A":
                    {
                        return 4.0;
                    }
                case "A-":
                    {
                        return 3.7;
                    }
                case "B+":
                    {
                        return 3.3;
                    }
                case "B":
                    {
                        return 3.0;
                    }
                case "B-":
                    {
                        return 2.7;
                    }

                case "C+":
                    {
                        return 2.3;
                    }
                case "C":
                    {
                        return 2.0;
                    }
                case "C-":
                    {
                        return 1.7;
                    }
                case "D+":
                    {
                        return 1.3;
                    }
                case "D":
                    {
                        return 1.0;
                    }
                case "F":
                    {
                        return 0.0;
                    }
                    ;
                default:
                    {
                        return 0.0;

                    }
            }

        }

    }
}