using Microsoft.AspNetCore.Mvc;
using NewLifeHospital.DAL.Model;
using NewLifeHospital.DAL.Repository;
using NewLifeHospital.MVC.Models;

namespace NewLifeHospital.MVC.Controllers
{
    public class PatientInfoController : Controller
    {
        private readonly IRepository _repo;
        public PatientInfoController(IRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult RegisterForMembership()
        {
            try
            {
                return View();
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterForMembership(PatientInfo pObj)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(pObj);
                }

                PatientInfoDetail patient = new PatientInfoDetail { 
                    RegistrationId = pObj.RegistrationId,
                    PatientName = pObj.PatientName,
                    Age = pObj.Age,
                    Gender = pObj.Gender,
                    BloodGroup = pObj.BloodGroup,
                    ContactNumber = pObj.ContactNumber,
                    EmailId = pObj.EmailId,
                };

                bool result = _repo.RegisterForMembership(patient);

                if (result)
                {
                    return RedirectToAction(nameof(RegisterForMembership));
                }

                ModelState.AddModelError("", "Unable to register patient");
                return View(pObj);
            }
            catch
            {
                ModelState.AddModelError("", "An Error Occured");
                return View(pObj);
            }
        }

        [HttpGet]
        public IActionResult UpdateEmail()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateEmail(int RegistrationId, string EmailId)
        {
            try
            {
                bool result = _repo.UpdateEmail(RegistrationId, EmailId);
                if (result) {
                    return RedirectToAction(nameof(RegisterForMembership));
                }
                ModelState.AddModelError("", "Unable to update email");
                return View();
            }
            catch
            {
                ModelState.AddModelError("", "An Error Occured");
                return View();
            }
        }

        [HttpGet]
        public IActionResult CancelMembership()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelMembership(int registrationId)
        {
            try
            {
                bool result = _repo.CancelMembership(registrationId);

                if (result) {
                    return RedirectToAction(nameof(RegisterForMembership));
                }
                ModelState.AddModelError("", "Unable to Cancel Membership");
                return View();
            }
            catch
            {
                ModelState.AddModelError("", "An Error Occured");
                return View();
            }
        }
    }
}
