using Spacewood_Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Spacewood_Project.Controllers
{
    public class ItemController : Controller
    {
      
        private masterEntities db = new masterEntities();


        public ActionResult Index()
        {
            var items = db.Items.ToList();
            return View(items);
        }


        public ActionResult Details(int id)
        {
            var item = db.Items.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }


        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Item item)
        {
            if (ModelState.IsValid)
            {
                db.Items.Add(item);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(item);
        }

        [HttpGet]
    public ActionResult Edit(int Itemid)
    {
        var item = db.Items.Find(Itemid);
        if (item == null) return HttpNotFound();
        return View(item);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(Item item)
    {
        if (ModelState.IsValid)
        {
            db.Entry(item).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(item);
    }


    public ActionResult Delete(int ItemId)
    {
        var item = db.Items.Find(ItemId);
        if (item == null) return HttpNotFound();
        return View(item);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int ItemId)
    {
        var item = db.Items.Find(ItemId);
        db.Items.Remove(item);
        db.SaveChanges();
        return RedirectToAction("Index");
    }
}
}

