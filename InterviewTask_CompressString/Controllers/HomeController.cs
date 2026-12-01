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
            model.OriginalText ??= string.Empty;
            model.CompressedText ??= string.Empty;
            model.Error = null;

            model.OriginalMemorySize = 0;
            model.CompressedMemorySize = 0;

            if (!ModelState.IsValid)
            {
                model.Error = "Please check the input values.";
                return View(model);
            }

            try
            {
                CompressionResult result;

                if (operation == "compress")
                {
                    result = _compressionService.Compress(
                        model.OriginalText, model.SepparationSymbol);

                    model.CompressedText = result.Text;
                }
                else if (operation == "decompress")
                {
                    result = _compressionService.Decompress(
                        model.CompressedText, model.SepparationSymbol);

                    model.OriginalText = result.Text;
                }
                else
                {
                    model.Error = "Unknown operation.";
                    return View(model);
                }

                model.OriginalMemorySize = result.OriginalMemorySize;
                model.CompressedMemorySize = result.CompressedMemorySize;
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException)
            {
                model.Error = ex.Message;
            }

            // Update the form with the new values.
            ModelState.Clear();

            return View(model);
        }
    }
}