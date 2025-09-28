using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Property_Management_System.Models;

namespace Property_Management_System.Controllers
{
    public class BookingController : Controller
    {
        private BookingDb bookingDb = new BookingDb();
        private CustomerDb customerDb = new CustomerDb();
        private CategoriesDb catdb = new CategoriesDb();
        private TypesDb typesdb = new TypesDb();

        // GET: Booking
        public ActionResult ListAllBookings()
        {

            if (Session["username"] != null)
            {

                List<Booking> bookings = bookingDb.ListAllBookings();
                return View(bookings);
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }
        }

        // GET: Booking/Create
        public ActionResult AddBooking()
        {

            if (Session["username"] != null)
            {

                ViewBag.Customers = new SelectList(customerDb.ListAllCustomersForDropdown(), "Value", "Text");
                ViewBag.Categories = new SelectList(catdb.ListAllCategories(), "CategoryId", "CategoryName");
                ViewBag.Types = new SelectList(typesdb.GetTypesFromDatabase(), "TypeId", "TypeName");

                string latestAppNumber = bookingDb.GetLatestAppNumber();

                // Increment the application number for the new entry
                string newAppNumber = bookingDb.IncrementAppNumber(latestAppNumber);

                // Create a new Booking object with the generated application number
                Booking booking = new Booking
                {
                    AppNumber = newAppNumber
                };

                return View(booking);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }

        }


        // POST: Booking/Create
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddBooking(Booking booking)
        {
           
                if (ModelState.IsValid)
                {
                  
                    bookingDb.AddBooking(booking);

                 
                    return RedirectToAction("ListAllBookings");
                }

              
                ViewBag.Customers = new SelectList(customerDb.ListAllCustomersForDropdown(), "Value", "Text", booking.Cust_ID);
                ViewBag.Categories = new SelectList(catdb.ListAllCategories(), "CategoryId", "CategoryName", booking.CategoryId);
                ViewBag.Types = new SelectList(typesdb.GetTypesFromDatabase(), "TypeId", "TypeName", booking.TypeId);

                return View(booking);
            }




        //Get: edit booking 

        [HttpGet]
        public ActionResult EditBooking(int id)
        {

            if (Session["username"] != null)
            {

                var booking = bookingDb.GetBookingById(id);

                if (booking == null)
                {
                    return HttpNotFound();
                }

                ViewBag.Customers = new SelectList(customerDb.ListAllCustomersForDropdown(), "Value", "Text");
                ViewBag.Categories = new SelectList(catdb.ListAllCategories(), "CategoryId", "CategoryName");
                ViewBag.Types = new SelectList(typesdb.GetTypesFromDatabase(), "TypeId", "TypeName");

                return View(booking);
            }


            else
            {
                return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditBooking (Booking booking)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int result = bookingDb.UpdateBooking(booking);

                    if (result > 0)
                    {
                        TempData["SuccessMessage"] = "Booking Updated Succesfully";
                        return RedirectToAction("ListAllBookings");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Error Updating Booking";
                    }
                }
                catch (Exception ex)
                {

                    ModelState.AddModelError("", "An error occurred while updating the Bookings.");
                }
            }


            ViewBag.Customers = new SelectList(customerDb.ListAllCustomersForDropdown(), "Value", "Text");
            ViewBag.Categories = new SelectList(catdb.ListAllCategories(), "CategoryId", "CategoryName");
            ViewBag.Types = new SelectList(typesdb.GetTypesFromDatabase(), "TypeId", "TypeName");
            return View(booking);
        }


        [HttpGet]
        public ActionResult CancelBooking(int id)
        {

            if (Session["username"] != null)
            {

                //TempData["Deleteconfirmation"] = "Are you sure to delete file";
                ViewBag.bookingId = id;

                return View();
            }

            else
            {
                return RedirectToAction("Index", "Login");
            }

        }

        [HttpPost]
        public ActionResult CancelBookingConfirmed(int id)
        {
            int result = bookingDb.DeActiveBooking(id);

            if (result > 0)
            {

                TempData["SuccessMessage"] = "Booking Cancelled successfully.";
            }
            else
            {

                ModelState.AddModelError("", "Failed to Cancel Bookings.");
            }
            return RedirectToAction("ListAllBookings");
        }



    }
}
