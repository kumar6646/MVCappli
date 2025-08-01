using MVCappli.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCappli.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }
        //get
        //Get 
        /*
         * HTTP GET is used to retrieve data from the server.
         * HTTP verbs are used to perform actions on the server.
         * HTTP get is used to retrieve data from the server.
         */
        public ActionResult Login()
        {
            // This action method can be used to display the login form.
            return View(new LoginModel());//sends empty model to the view
        }
        //post
        /*
         * HTTP POST is used to send data to the server.
         * Post is used to submit data to the server.
         * HTTP POST is used to create or update a resource on the server.
         */
        [HttpPost]
        public ActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                if(model.Username == "admin" || model.Password == "123")
                {
                    //ModelState.AddModelError("", "Username and Password are required.");
                    ViewBag.Message="Login Successful";
                   // return View(model);
                }
                else
                {
                    ViewBag.Message = "Invalid Username or Password";
                }
                // Here you would typically check the credentials against a database or other data source.
                // For demonstration purposes, let's assume the login is always successful.
                // In a real application, you would implement proper authentication logic here.
                // Redirect to a different action or return a success message.
              //  return RedirectToAction("Index", "Home");
            }
            return View(model);
        }
    }
}