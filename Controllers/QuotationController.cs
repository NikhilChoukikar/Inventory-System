using Spacewood_Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Net;
using Spacewood_Project.Models.ViewModel;
namespace Spacewood_Project.Controllers
{
    public class QuotationController : Controller
    {

        
        private masterEntities db = new masterEntities();
        private const decimal Gst_Rate = 18.0m;


        [HttpGet]
        public ActionResult CalculateQuotation(string issueIds)
        {
            if (string.IsNullOrEmpty(issueIds))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "No issues selected.");
            }

            var issueIdList = issueIds.Split(',').Select(int.Parse).ToList();

            var issues = db.Issues.Include(i => i.Item).Where(i => issueIdList.Contains(i.IssueId)).ToList();

            if (issues.Count == 0)
            {
                return HttpNotFound("No issues found for the selected IDs.");
            }

            var viewModel = new QuotationViewModel
            {
                Quotations = issues.Select(issue => CalculateQuotation(issue)).ToList()
            };

            viewModel.GrandTotal = (decimal)viewModel.Quotations.Sum(q => q.Total);
            viewModel.TotalTax = (decimal)viewModel.Quotations.Sum(q => q.Tax + q.TaxInstallation + q.TaxDesign);
            viewModel.TotalDiscount = (decimal)viewModel.Quotations.Sum(q => q.DiscountedAmount);

            return View(viewModel);
        }


        [NonAction]
        private Quotation CalculateQuotation(Issue issue)
        {
            var quotation = new Quotation
            {
                ItemId = issue.ItemId,
                ItemCode = issue.ItemCode,
                ItemName = issue.ItemName,
                Quantity = issue.Quantity,
                Rate = issue.Rate
            };

             quotation.Amount = issue.Quantity * issue.Rate;

            decimal discountedAmount = (decimal)quotation.Amount * (1 - (decimal)(issue.DiscountPercentage ?? 0) / 100);
            quotation.DiscountedAmount = (int)discountedAmount;

            quotation.TaxRate = (int)Gst_Rate;
            decimal baseAmount = discountedAmount / (1 + Gst_Rate / 100);
            quotation.Tax = (int)(discountedAmount - baseAmount);
            quotation.TotalProduct = (int)discountedAmount + (int)quotation.Tax;

            if (issue.IsInstallationapplied ?? false)
            {
                quotation.InstallationServiceCharges = issue.InstallationChargePercentage ?? 0;
                quotation.AmountInstallation = discountedAmount * (issue.InstallationChargePercentage ?? 0) / 100;
                quotation.TaxRateInstallation = Gst_Rate;

                decimal installationBase = (decimal)quotation.AmountInstallation / (1 + Gst_Rate / 100);
                quotation.TaxInstallation = (int)(quotation.AmountInstallation - installationBase);
                quotation.TotalInstallation = (int)(quotation.AmountInstallation + quotation.TaxInstallation);
            }
            else
            {
                quotation.TotalInstallation = 0;
                quotation.TaxInstallation = 0;
            }


            if (issue.IsDesignApplied ?? false)
            {
               quotation.DesignServiceCharges = issue.DesignChargePercentage ?? 0;
                quotation.AmountDesign = discountedAmount * (issue.DesignChargePercentage ?? 0) / 100;
                quotation.TaxRateDesign = Gst_Rate;

                decimal designBase = (decimal)quotation.AmountDesign / (1 + Gst_Rate / 100);
                quotation.TaxDesign = (int)(quotation.AmountDesign - designBase);
                quotation.TotalDesign = (int)(quotation.AmountDesign + quotation.TaxDesign);
            }
            else
            {
                quotation.TotalDesign = 0;
                quotation.TaxDesign = 0;
            }

            quotation.Total = (int)(quotation.TotalProduct + quotation.TotalInstallation + quotation.TotalDesign);

            return quotation;
        }
    }
}