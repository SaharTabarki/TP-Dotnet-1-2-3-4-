
using ASPCoreFirstApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;

    public CustomerController(RentalDbContext db)
    {
        _db = db;
    }
     public async Task<IActionResult> Index()
{
     var query = _db.Customers
        .AsNoTracking()
        .Include(c => c.MembershipType)
        .OrderBy(c => c.Name);

    Console.WriteLine("SQL généré avec Include :");
    Console.WriteLine(query.ToQueryString());

    var customers = await query.ToListAsync();

    return View(customers);
}
public async Task<IActionResult> IndexSelect()
{
     var query = _db.Customers
        .AsNoTracking()
        .OrderBy(c => c.Name)
        .Select(c => new CustomerListItemViewModel
        {
            Name = c.Name,
            Email = c.Email,
            MembershipTypeName = c.MembershipType!.Name,
            DiscountPercent = c.MembershipType!.DiscountPercent
        });

    // Afficher le SQL généré
    Console.WriteLine("SQL avec Select :");
    Console.WriteLine(query.ToQueryString());

    var customers = await query.ToListAsync();

    return View("IndexSelect", customers);
}
// Afficher le formulaire
public IActionResult Create()
{
    LoadMemberships();
    return View();
}

// Recevoir les données du formulaire
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Customer c)
{
    if (!ModelState.IsValid)
    {
        LoadMemberships();

        ViewBag.Errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        return View(c);
    }

    _db.Customers.Add(c);
    _db.SaveChanges();

    return RedirectToAction(nameof(Index));
}

// Charger les types d'abonnement
private void LoadMemberships()
{
    ViewBag.Memberships = _db.MembershipTypes
        .AsNoTracking()
        .Select(m => new SelectListItem
        {
            Text = m.Name,
            Value = m.Id.ToString()
        })
        .ToList();
}
}
