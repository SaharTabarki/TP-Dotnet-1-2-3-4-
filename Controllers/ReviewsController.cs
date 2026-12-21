
using Microsoft.AspNetCore.Mvc;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.Models.MongoDB;

namespace ASPCoreFirstApp.Controllers;

public class ReviewsController : Controller
{
    private readonly ReviewService _reviewService;

    public ReviewsController(ReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public async Task<IActionResult> Index()
    {
        var reviews = await _reviewService.GetAllAsync();

        return View(reviews);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Review review)
    {
        await _reviewService.CreateAsync(review);

        return RedirectToAction(nameof(Index));
    }
}
