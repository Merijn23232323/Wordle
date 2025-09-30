using Microsoft.AspNetCore.Mvc;
using Wordle.Data;
using Wordle.Extensions;


namespace Wordle.Models
{
    public class GameController : Controller
    {
        private readonly WordleContext _context;

        public GameController(WordleContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string selectedWord = HttpContext.Session.GetString("SelectedWord");

            // Sla het geselecteerde woord 1x op in de sessie
            if (selectedWord == null)
            {
                var words = _context.Wordcs.ToList();
                var random = new Random();
                selectedWord = words[random.Next(words.Count)].Letters;
                HttpContext.Session.SetString("SelectedWord", selectedWord);
            }

            // Haal guesses op (of maak nieuwe lijst)
            var guesses = HttpContext.Session.GetObject<List<string>>("Guesses") ?? new List<string>();

            // Bepaal of het spel afgelopen is
            bool gameOver = guesses.Contains(selectedWord) || guesses.Count >= 6;

            if (gameOver)
            {
                ViewBag.GameOver = true;
                ViewBag.SelectedWord = selectedWord;

            }

            return View(guesses);
        }



        [HttpPost]
        public IActionResult Guess(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Length != 5)
            {
                TempData["Error"] = "Voer exact 5 letters in.";
                return RedirectToAction("Index");
            }

            input = input.ToLower();

            var guesses = HttpContext.Session.GetObject<List<string>>("Guesses") ?? new List<string>();
            if (guesses.Count < 6) // max 6 pogingen
            {
                guesses.Add(input);
                HttpContext.Session.SetObject("Guesses", guesses);
            }

            return RedirectToAction("Index");
        }
    }
}
