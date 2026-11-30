using InterviewTask_CompressString.Models;
using InterviewTask_CompressString.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewTask_CompressString.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICompressionService _compressionService;

        public HomeController(ICompressionService compressionService)
        {
            _compressionService = compressionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CompressionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CompressionViewModel model, string operation)
        {
            if (operation == "compress")
            {
                model.CompressedText = _compressionService.Compress(
                    model.OriginalText ?? "", model.SepparationSymbol);
            }
            else if (operation == "decompress")
            {
                model.OriginalText = _compressionService.Decompress(
                    model.CompressedText ?? "", model.SepparationSymbol);
            }

            ModelState.Clear();

            return View(model);
        }
    }
}