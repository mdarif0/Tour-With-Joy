using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using TourWithJoy.Models;
using System.IO;


public class AdminToursController : AdminBaseController
{
    private TourWithJoyContext db = new TourWithJoyContext();

    public ActionResult Index()
    {
        return View(db.Tours.ToList());
    }

    public ActionResult Create()
    {
        return View(new Tour());
    }


    [HttpPost]
    public ActionResult Create(Tour tour, HttpPostedFileBase TourImage)
    {
        if (TourImage != null && TourImage.ContentLength > 0)
        {
            
            string fileName = Path.GetFileName(TourImage.FileName);
            string folderPath = Server.MapPath("~/Content/TourImages/");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName);
            TourImage.SaveAs(fullPath);

            tour.ImagePath = "/Content/TourImages/" + fileName;
        }
        tour.IsActive = true;
        db.Tours.Add(tour);
        db.SaveChanges();
        return RedirectToAction("Index");
    }


    public ActionResult Edit(int id)
    {
        var tour = db.Tours.Find(id);
        return View(tour);
    }

    [HttpPost]
    public ActionResult Edit(Tour tour, HttpPostedFileBase TourImage)
    {
        var existingTour = db.Tours.Find(tour.TourId);

        if (existingTour == null)
            return HttpNotFound();

        existingTour.TourName = tour.TourName;
        existingTour.DurationDays = tour.DurationDays;
        existingTour.Price = tour.Price;
        existingTour.Description = tour.Description;

        if (TourImage != null && TourImage.ContentLength > 0)
        {
            string fileName = Path.GetFileName(TourImage.FileName);
            string folderPath = Server.MapPath("~/Content/TourImages/");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName);
            TourImage.SaveAs(fullPath);

            existingTour.ImagePath = "/Content/TourImages/" + fileName;
        }

        db.SaveChanges();
        return RedirectToAction("Index");
    }


    public ActionResult Delete(int id)
    {
        var tour = db.Tours.Find(id);
        db.Tours.Remove(tour);
        db.SaveChanges();
        return RedirectToAction("Index");
    }
    // this is added new 
    public ActionResult ToggleStatus(int id)
    {
        var tour = db.Tours.Find(id);
        if (tour != null)
        {
            tour.IsActive = !tour.IsActive;
            db.SaveChanges();
        }
        return RedirectToAction("Index");
    }

}
