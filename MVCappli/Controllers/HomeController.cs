using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCappli.Controllers
{
    public class HomeController : Controller
    {
        /*
         * HTML Helper methods are used to generate HTML elements in the view.
         * HTML Helpers are methods that return an HTML string.
         * HTML Helpers are used to create form elements, links, and other HTML elements.
         * Html.textBoxFor, Html.DropDownListFor, Html.CheckBoxFor, Html.RadioButtonFor, Html.LabelFor, 
         * Html.ValidationMessageFor are some of the HTML Helper methods.
         * HTML.TextBoxFor is used to create a text box for a model property.
         * Syntax:@Html.TextBoxFor(model => model.PropertyName, 
         * new { @class = "form-control", placeholder = "Enter value" })
         * HTml.TextAreaFor is used to create a text area for a model property.
         * syntax: @Html.TextAreaFor(model => model.PropertyName,"comments");
         * Html.CheckBoxFor is used to create a checkbox for a model property.
         * syntax: @Html.CheckBoxFor(model => model.PropertyName, new { @class = "form-check-input" })
         * Html.RadioButtonFor is used to create a radio button for a model property.
         * syntax: @Html.RadioButtonFor(model => model.PropertyName, "value", new { @class = "form-check-input" })
         * Html.DropDownListFor is used to create a dropdown list for a model property. 
         * syntax: @Html.DropDownListFor(model => model.PropertyName, new SelectList(Model.SelectListItems, "Value", "Text"),
         * new { @class = "form-select" })
         * Html.HiddenFor is used to create a hidden input field for a model property.
         * Syntax: @Html.HiddenFor(model => model.PropertyName)
         * Html.passwordFor is used to create a password input field for a model property.
         * Syntax: @Html.PasswordFor(model => model.PropertyName, new { @class = "form-control", placeholder = "Enter password" })
         * 
         * HTML.Label is used to create a label for a model property.
         * syntax:
         * @html.Label("PropertyName", "Label Text", new { @class = "form-label" })
         * html.actionLink is used to create a link to an action method.
         * syntax:
         * @Html.ActionLink("Link Text", "ActionName", "ControllerName", new 
         * { id = Model.Id }, new { @class = "btn btn-primary" })
         * 
         * 
         * 
         * 
         */
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult ContactModelData()
        {
            // return View();
            // This action method can be used to return a model with data for the contact form.
            // For example, you can create a ContactModel instance and pass it to the view.
            var contactModel = new Models.ContactModel
            {
                Name = "John Doe",
                Email = "john@gmail.com",
                Subject = "Inquiry",
                Message = "This is a sample message.",
                Subscribe = true
            };
            return View(contactModel);
        }
    }
}