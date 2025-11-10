
using CalculatorApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalculatorApp.Controllers
{
    public class CalculatorController : Controller
    {
        public ViewResult Index()
        {
            // return the Index view with the current list of 
            // Calc object in Repository
            
            return View(Repository.Calculators);
        }

        public ViewResult Details(string id)
        {
            // Use id to find the corresponding Calc
            Calc calc = Repository.GetBySerialNr(id);
            // object in Repository (code re-use!).
            // This object must then be return with the
            // default view.
            // No validation needs to be done at this stage,
            // it is assumed the Calc object will be found in
            // Repository.0
            
            return View(calc);
         
        }

        [HttpGet]
        public ViewResult Create()
        {
            // Return the default view.
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ViewResult Create(Calc calc)
        {
            // Check whether there have been any validation problems.
            if (ModelState.IsValid)
            {
                Repository.AddCalculator(calc);
                ViewBag.SuccessMessage = $"Calculator with serial number {calc.SerialNr} was successfully added!";
                return View(calc);
                
            }

            // Repository should be updated (code re-use!), and the Create view should
            // be returned with calc only if MVC has successfully validated 
            // the input according to the defined constraints. Otherwise, the 
            // default view must be returned.
           
            return View(calc);

        }

        [HttpGet]
        public ViewResult Edit(string id)
        {
            // Use id to find the corresponding Calc 
            // object in Repository (code re-use!).
            // This object must then be return with the
            // default view.
            // No validation needs to be done at this stage,
            // it is assumed the Calc object will be found in
            // Repository.
             var calc = Repository.GetBySerialNr(id);
            return View(calc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ViewResult Edit(Calc calc)
        {
            // Check whether there have been any validation problems.


            if (ModelState.IsValid)
            {
              
                Repository.UpdateCalculator(calc);
                ViewBag.SuccessMessage = $"Calculator with serial number {calc.SerialNr} was successfully Updated!";
                return View(calc);
            }


        // Repository should be updated (code re-use!), and the Edit view should
        // be returned with calc only if MVC has successfully validated 
        // the input according to the defined constraints. Otherwise, the 
        // default view must be returned.
       
            return View(calc);





        }

        [HttpGet]
        public ViewResult Delete(string id)
        {
            // Use id to find the corresponding Calc 
            // object in Repository (code re-use!).
            // This object must then be return with the
            // default view.
            // No validation needs to be done at this stage,
            // it is assumed the Calc object will be found in
            // Repository.
             Calc calc =  Repository.GetBySerialNr(id);
            return View(calc);
        }

        [HttpPost ]
        [ValidateAntiForgeryToken]
        public ViewResult Delete(Calc calc)
        {
            Repository.RemoveCalculator(calc.SerialNr);
            // Repository should be updated (code re-use!), 
            // and the default view should be returned
            ViewBag.SuccessMessage = $"Calculator with serial number {calc.SerialNr} was successfully deleted!";
            return View(calc);

        }
        
    }
}

