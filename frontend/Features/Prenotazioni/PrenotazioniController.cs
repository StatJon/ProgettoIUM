using backend.Services.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;

namespace frontend.Features.Prenotazioni
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [Alerts]
    [ModelStateToTempData]
    public partial class PrenotazioniController : Controller
    {
        private readonly SharedService _sharedService;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public PrenotazioniController(
            SharedService sharedService,
            IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _sharedService = sharedService;
            _sharedLocalizer = sharedLocalizer;
        }
 [HttpGet]
        public virtual async Task<IActionResult> Index()
        {
            var model = new IndexViewModel();
            //backend popola model
            return View(model);
        }

        [HttpGet]
        public virtual IActionResult Create()
        {
            var model = new PrenotazioneFormViewModel();
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Create(PrenotazioneFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            //backend salva
            TempData["Success"] = _sharedLocalizer["Prenotazione confermata"].Value;
            return RedirectToAction(nameof(Index));
        }
    }
}        