using Property_Management_System.Models;
using Property_Management_System.Models.DatabaseAccessLayer;
using Property_Management_System.Models.Projects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Property_Management_System.Controllers
{
    public class ProjectController : Controller
    {
        DBAccess db = new DBAccess();

        // GET: Project
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult CreateNewProject()
        {
            return View();
        }

        public ActionResult Phase()
        {
            return View();
        }


        public JsonResult CreateProject(Project project)
        {
            try
            {
              

                // Call your method to create the project
                int result = db.CreateProject(project);

                if (result != 0)
                {
                    return Json(new { success = true, message = "Project Created successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Error adding Project." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error adding Project: " + ex.Message });
            }
        }



        public JsonResult AddPhase(PhaseModel PhaseObj)
        {
            JsonResult sumthing = Json(db.AddPhase(PhaseObj), JsonRequestBehavior.AllowGet);
            return sumthing;

        }

        public ActionResult ProjectList()
        {

            DataTable dt = db.GetAllProjects();

            return View(dt);
        }

        public JsonResult GetAllProjects()
        {
            return Json(db.GetProjectList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoadPhaseData()
        {
            return Json(db.LoadPhaseData(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPhaseByID(int ID)
        {
            var Phases = db.GetPhaseByID(ID);
            return Json(Phases, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdatePhase(PhaseModel PhaseObj)
        {
            return Json(db.UpdatePhase(PhaseObj), JsonRequestBehavior.AllowGet);
        }
    }
}