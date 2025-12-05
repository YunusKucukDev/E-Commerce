using Basics.Models;
using Microsoft.AspNetCore.Mvc;


namespace Basics.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index1()
        {

            var date = $"Register date : {DateTime.Now.ToString()}";
            return View("index1", date);
        }

        public IActionResult Index2()
        {
            var examples = new String[]
            {
                "example1",
                "example2",
                "example3"

            };
            return View("index2", examples);
        }

        public IActionResult index3()
        {
            List<Employee> list = ListOfEmployeMethod();
            return View("index3", list);
        }




        

        private static List<Employee> ListOfEmployeMethod()
        {
            return new List<Employee>()
            {
                new Employee(){EmployeID = 1 , Age = 10 , FirstName = "Yunus1" ,LastName ="Küçük1" },
                new Employee(){EmployeID = 2 , Age = 20 , FirstName = "Yunus2" ,LastName ="Küçük2" },
                new Employee(){EmployeID = 3 , Age = 30 , FirstName = "Yunus3" ,LastName ="Küçük3" },
                new Employee(){EmployeID = 4 , Age = 40 , FirstName = "Yunus4" ,LastName ="Küçük4"}
            };
        }
    }
}