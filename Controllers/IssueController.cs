using Spacewood_Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace Spacewood_Project.Controllers
{
    public class IssueController : Controller
    {
        private masterEntities db = new masterEntities();

        public ActionResult Index()
        {
            var issues = db.Issues.Include(i => i.Item).ToList();
            return View(issues);
        }


        [HttpPost]
        public ActionResult SelectForQuotation(List<int> selectedIssueIds)
        {
            if (selectedIssueIds == null || !selectedIssueIds.Any())
            {
                ModelState.AddModelError("", "Please select at least one issue.");
                return RedirectToAction("Index");
            }
            
            return RedirectToAction("CalculateQuotation", "Quotation",new { issueIds = string.Join(",", selectedIssueIds) });
        }
    

    public ActionResult Create()
        {
            ViewBag.ItemId = new SelectList(db.Items, "ItemId", "ItemName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Issue issue)
        {
            if (ModelState.IsValid)
            {

                var item = db.Items.Find(issue.ItemId);
                if (item == null)
                {

                    ModelState.AddModelError("ItemId", "Item not found.");
                    ViewBag.ItemId = new SelectList(db.Items, "ItemId", "ItemName", issue.ItemName);
                    return View(issue);
                }


                if (item.Quantity < issue.Quantity)
                {
                    ModelState.AddModelError("Quantity", "Not enough stock available.");
                    ViewBag.ItemId = new SelectList(db.Items, "ItemId", "ItemName", issue.ItemName);
                    return View(issue);
                }


                item.Quantity -= issue.Quantity;


                db.Issues.Add(issue);


                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving changes. Please try again.");
                    ViewBag.ItemId = new SelectList(db.Items, "ItemId", "ItemName", issue.ItemName);
                    return View(issue);
                }


                return RedirectToAction("Index");
            }

            ViewBag.ItemId = new SelectList(db.Items, "ItemId", "ItemName", issue.ItemName);
            return View(issue);
        }


        public ActionResult Delete(int id)
        {

            var issue = db.Issues.Include(i => i.Item).FirstOrDefault(i => i.IssueId == id);

            if (issue == null)
            {
                return HttpNotFound();
            }

            return View(issue);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {

            var issue = db.Issues.Include(i => i.Item).FirstOrDefault(i => i.IssueId == id);

            if (issue == null)
            {

                return HttpNotFound();
            }


            var item = db.Items.Find(issue.ItemId);

            if (item != null)
            {

                item.Quantity += issue.Quantity;
            }


            db.Issues.Remove(issue);

            try
            {

                db.SaveChanges();
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("", "An error occurred while deleting the issue. Please try again.");
                return RedirectToAction("Index");
            }


            return RedirectToAction("Index");
        }
    }

}
