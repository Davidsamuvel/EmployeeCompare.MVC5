using EmployeeCompare.Mvc5.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace EmployeeCompare.Mvc5.Controllers
{
    public class CompareController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();

        // GET: Compare
        public ActionResult Index(string key = "id")
        {
            // 1. Get Table A (EmployeesA) - 5 records
            var listA = db.EmployeesA.Take(5).ToList();

            // 2. Get Table B (EmployeesB) - 5 records
            var listB = db.EmployeesB.Take(5).ToList();

            // 3. Compare Tables
            var diffs = GetDifferences(listA, listB, key);

            ViewBag.EmployeeA = listA;
            ViewBag.EmployeeB = listB;
            ViewBag.ComparisonKey = key;

            return View(diffs);
        }

        private List<EmployeeDifference> GetDifferences(List<EmployeeA> listA, List<EmployeeB> listB, string key)
        {
            var diffs = new List<EmployeeDifference>();

            if (key.Equals("id", StringComparison.OrdinalIgnoreCase))
            {
                // Compare by EmployeeId
                var allIds = listA.Select(x => x.EmployeeId)
                                  .Union(listB.Select(x => x.EmployeeId));

                foreach (var id in allIds)
                {
                    var a = listA.FirstOrDefault(x => x.EmployeeId == id);
                    var b = listB.FirstOrDefault(x => x.EmployeeId == id);

                    if (a != null && b == null)
                    {
                        diffs.Add(new EmployeeDifference
                        {
                            EmployeeId = a.EmployeeId,
                            Name = a.Name,
                            EmailA = a.Email,
                            DepartmentA = a.Department,
                            Status = "Only in A"
                        });
                    }
                    else if (a == null && b != null)
                    {
                        diffs.Add(new EmployeeDifference
                        {
                            EmployeeId = b.EmployeeId,
                            Name = b.Name,
                            EmailB = b.Email,
                            DepartmentB = b.Department,
                            Status = "Only in B"
                        });
                    }
                    else if (a != null && b != null)
                    {
                        if (!string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase) ||
                            !string.Equals(a.Email, b.Email, StringComparison.OrdinalIgnoreCase) ||
                            !string.Equals(a.Department, b.Department, StringComparison.OrdinalIgnoreCase))
                        {
                            diffs.Add(new EmployeeDifference
                            {
                                EmployeeId = id,
                                Name = a.Name ?? b.Name,
                                EmailA = a.Email,
                                EmailB = b.Email,
                                DepartmentA = a.Department,
                                DepartmentB = b.Department,
                                Status = "Mismatch"
                            });
                        }
                    }
                }
            }
            else if (key.Equals("name", StringComparison.OrdinalIgnoreCase))
            {
                // Compare by Name
                var allNames = listA.Select(x => x.Name)
                                    .Union(listB.Select(x => x.Name), StringComparer.OrdinalIgnoreCase);

                foreach (var name in allNames)
                {
                    var a = listA.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                    var b = listB.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                    if (a != null && b == null)
                    {
                        diffs.Add(new EmployeeDifference
                        {
                            EmployeeId = a.EmployeeId,
                            Name = a.Name,
                            EmailA = a.Email,
                            DepartmentA = a.Department,
                            Status = "Only in A"
                        });
                    }
                    else if (a == null && b != null)
                    {
                        diffs.Add(new EmployeeDifference
                        {
                            EmployeeId = b.EmployeeId,
                            Name = b.Name,
                            EmailB = b.Email,
                            DepartmentB = b.Department,
                            Status = "Only in B"
                        });
                    }
                    else if (a != null && b != null)
                    {
                        if (!string.Equals(a.Department, b.Department, StringComparison.OrdinalIgnoreCase))
                        {
                            diffs.Add(new EmployeeDifference
                            {
                                EmployeeId = a.EmployeeId,
                                Name = name,
                                EmailA = a.Email,
                                EmailB = b.Email,
                                DepartmentA = a.Department,
                                DepartmentB = b.Department,
                                Status = "Mismatch"
                            });
                        }
                    }
                }
            }

            return diffs.OrderBy(d => d.EmployeeId ?? int.MaxValue).ToList();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
