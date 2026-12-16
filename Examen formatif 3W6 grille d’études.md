# Examen formatif 3W6 : grille d’études

## Bloc 1 : Traduction (7 points)

### Question probable

« Le site doit exister en français et en anglais. Traduisez la vue Create du Cinéphile ainsi que les noms de champs et les messages d’erreur du modèle Cinephile . »

### Étapes

1. Dans le modèle, repère chaque `[Display(Name = "...")]`. Ce texte devient la clé dans les fichiers resx.
2. Sur chaque `StringLength` et sur le `Range`, ajoute `ErrorMessage = "UneClé"`:

   ```
   public class Cinephile
   {
       public int Id { get; set; }
   
       [Display(Name = "Email")]
       [StringLength(50, MinimumLength = 5, ErrorMessage = "InvalidLength")]
       public string Email { get; set; }
   
       [Display(Name = "Name")]
       [StringLength(30, MinimumLength = 2, ErrorMessage = "InvalidLength")]
       public string Name { get; set; }
   
       [Display(Name = "Monthly Films Watched")]
       [Range(0, 100, ErrorMessage = "InvalidRange")]
       public int MonthlyFilmsWatched { get; set; }
   }
   ```
3. Crée deux fichiers resx pour le modèle (français et anglais):\
Clic droit sur le dossier Resources › Ajouter › Nouvel élément › Fichier de ressources\
`Models.Cinephile.fr.resx` et `Models.Cinephile.en.resx`&#32;
4. Remplis-les : noms des champs, puis messages d’erreur avec `{0}`, `{1}`, `{2}`:\
**Modèle, français**
   - Email = Adresse e-mail
   - Name = Nom
   - Monthly Films Watched = Films vus par mois
   - InvalidLength = `{0} doit contenir entre {2} et {1} caractères.`
   - InvalidRange = `{0} doit être compris entre {1} et {2}.`

   **Modèle, anglais**
   - Email = Email
   - Name = Name
   - Monthly Films Watched = Monthly films watched
   - InvalidLength = `{0} must be between {2} and {1} characters.`
   - InvalidRange = `{0} must be between {1} and {2}.`
5. Crée deux fichiers resx pour la vue Create:\
`Views.Cinephile.Create.fr.resx` et `Views.Cinephile.Create.en.resx` (la vue est dans Views/Cinephile)
6. Dans la vue, remplace chaque texte fixe par `@Locals["Clé"]`:

   ```
   <h1>@Locals["Create"]</h1>
   <h4>@Locals["Cinephile"]</h4>
   ...
   <input type="submit" value="@Locals["Create"]" class="btn btn-primary" />
   ```

## Bloc 2 : Services (5 points)

### Question probable

« Le calcul des statistiques est écrit dans l’action Index du contrôleur. Déplacez-le dans un service StatsFilmsService qui a une interface, puis utilisez ce service dans le contrôleur. »

### Étapes

1. Crée la classe `StatsFilmsService` (par exemple dans un dossier Services).
2. Injecte le DbContext dans son constructeur:&#32;

   ```
   private readonly ApplicationDbContext _context;
   
       public StatsFilmsService(ApplicationDbContext context)
       {
           _context = context;
       }
   ```
3. Crée la méthode `ObtenirStats` et copie-y tout le code de Index. Elle retourne le `StatsFilmsQ2VM`:\


   ```
   public async Task<StatsFilmsQ2VM> ObtenirStats()
       {
           // ICI : tout le code de calcul copié depuis l'action Index
           StatsFilmsQ2VM vm = new StatsFilmsQ2VM();
           // ... remplir vm ...
           return vm;
       }
   ```
4. Extrais l’interface (clic droit sur le nom de la classe › Actions rapides › Extraire l’interface).
5. Dans `Program.cs`, enregistre le service avec son interface:

   ```
   // Program.cs, AVANT builder.Build()
   builder.Services.AddScoped<IStatsFilmsService, StatsFilmsService>();
   ```
6. Dans le contrôleur, injecte l’interface (pas la classe):

   ```
   private readonly IStatsFilmsService _statsService;
   
   public FilmController(IStatsFilmsService statsService)
   {
       _statsService = statsService;
   }
   ```
7. Dans l’action Index, appelle `ObtenirStats` et envoie le résultat à la vue:\
\
public async Task\<IActionResult> Index()\
{\
&#32;   StatsFilmsQ2VM vm = await \_statsService.ObtenirStats();\
&#32;   return View(vm);\
}

- Pense aux `using` : le `StatsFilmsQ2VM`, le DbContext et le namespace des services.

## Bloc 3 : JS / jQuery (7 points, dont 1 pour parseInt)

### Questions probables

**A. Highlight.** « Ajoutez un champ de durée minimale et un bouton. Au clic, surlignez en jaune les films dont la durée est supérieure ou égale à cette valeur. Les autres lignes ne doivent pas être surlignées. » Lis bien l’énoncé : supérieure ou égale (`>=`), ou strictement supérieure (`>`).

**B. Affichage.** « Ajoutez un champ de recherche et un bouton. Au clic, affichez seulement les films dont le titre contient le texte saisi, sans tenir compte des majuscules. Cachez les autres lignes. »

### Réponse

Exemple de HTML (les id et les classes seront ceux de l’examen) :

```html
<input type="number" id="dureeMin" />
<button id="btnSurligner">Surligner</button>

<input type="text" id="recherche" />
<button id="btnAfficher">Afficher</button>

<table id="tableFilms">
  <thead><tr><th>Titre</th><th>Durée</th></tr></thead>
  <tbody>
    <tr><td class="titre">Inception</td><td class="duree">148</td></tr>
    ...
  </tbody>
</table>
```

```javascript
$(function () {

    // A. HIGHLIGHT
    $("#btnSurligner").on("click", function () {
        let dureeMin = parseInt($("#dureeMin").val());

        $("#tableFilms tbody tr").each(function () {
            let duree = parseInt($(this).find(".duree").text());

            if (duree >= dureeMin) {
                $(this).css("background-color", "yellow");   // appliquer
            } else {
                $(this).css("background-color", "");         // retirer
            }
        });
    });

    // B. AFFICHAGE
    $("#btnAfficher").on("click", function () {
        let recherche = $("#recherche").val().toLowerCase();

        $("#tableFilms tbody tr").each(function () {
            let titre = $(this).find(".titre").text().toLowerCase();

            if (titre.includes(recherche)) {
                $(this).show();   // afficher
            } else {
                $(this).hide();   // retirer
            }
        });
    });

});
```

## Bloc 4 : AJAX (6 points)

### Question probable

« Sur la page Index, chaque film a un bouton Détails. Au clic, chargez les détails du film sans recharger la page et affichez-les dans le div prévu. Le div est caché au départ (classe hidden). »

### Étapes

1. **Contrôleur** : crée l’action `GetDetailsFilmPartiel(int id)`. Elle cherche le film avec l’id reçu.
2. Elle retourne `PartialView("nomDeLaVuePartielle", film)`.
3. Trouver la vue partielle (`@model Film`) qui affiche les détails.
4. **Vue Index** : sur le bouton, lis l’id du film (attribut `id`, ou l’attribut que le HTML fourni utilise).
5. Au clic, fais un `$.get(url, données, fonction)`.
6. Dans la fonction, mets le HTML reçu dans le div avec `.html(data)`, puis retire la classe `hidden`.

### Réponse

```
public async Task<IActionResult> Details(int id)
{
    //    Film? film = await _context.Films
    //    .Include(f => f.Genre)   // exemple : seulement si la vue affiche une donnée liée
    //    .FirstOrDefaultAsync(f => f.Id == id);

    //Plus probable que tu utilise le service et non le _dbcontext:
    Fiml film= await _serviceZ.GetByIdAsync(id);
    
    if (film == null)
        return NotFound();

    return PartialView("_FilmDetails", film); //change pour le nom du Partial
}
```

```
Exemple de vue Partielle ( Peut differer )

@foreach (var film in Model)
{
    <button class="btnDetails" id="@film.Id">Détails</button>
}

<div id="details" class="hidden"></div>
```

```javascript
$(function () {
    $(".btnDetails").on("click", function () { // Rassure toi que cest la bonne classe(.btnDetails)
        let idFilm = $(this).attr("id"); //ca lit la valeur de lattribut id du PartialViews

        $.get("/Film/Details", { "id": idFilm }, function (data) {
            $("#details").html(data);
            $("#details").removeClass("hidden");
        });
    });
});
```

## Bloc 5 : Upload d’image (5 points)

### Question probable

« Lors de la création d’un film, permettez de téléverser une affiche (propriété Affiche). Enregistrez le fichier dans le dossier des images et affichez l’affiche dans la page Index, avec une largeur de 200 px. »

### Étapes

1. **Vue Create** : ajoute `enctype="multipart/form-data"` à la balise `<form>`:
2. Ajoute un `<input type="file" asp-for="Affiche">`:\


   ```
   @* Create.cshtml *@
   <form method="post" enctype="multipart/form-data" asp-action="Create">
       ...
       <input type="file" asp-for="Affiche" class="form-control" />
       <span asp-validation-for="Affiche" class="text-danger"></span>
       ...
   </form>
   ```
3. **Contrôleur** : injecte `IWebHostEnvironment` dans le constructeur:

   ```
   private readonly ApplicationDbContext _context;
   private readonly IWebHostEnvironment _webHostEnvironment;
   
   public FilmController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
   {
       _context = context;
       _webHostEnvironment = webHostEnvironment;
   }
   ```
4. Dans l’action `Create` (POST), si `ModelState` est valide, récupère le fichier dans `Request.Form.Files`.
5. Crée un nom unique (Guid) et garde l’extension.
6. Copie le fichier dans le dossier des images avec un `FileStream`.

Mets `film.Affiche = nom + extension`, puis enregistre dans la base:

```
[HttpPost]
public async Task<IActionResult> Create(Film film)
{
    if (ModelState.IsValid)
    {
        string webRootPath = _webHostEnvironment.WebRootPath;
        var files = HttpContext.Request.Form.Files;

        if (files.Count > 0)
        {
            string fileName = Guid.NewGuid().ToString();
            var uploads = Path.Combine(webRootPath, "images");   // le dossier de l'énoncé
            var extension = Path.GetExtension(files[0].FileName);

            using (var filesStreams = new FileStream(Path.Combine(uploads, fileName + extension), FileMode.Create))
            {
                files[0].CopyTo(filesStreams);
            }

            film.Affiche = fileName + extension;
        }

        await _context.Films.AddAsync(film);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    return View(film);
}
```

7. **Vue Index** : ajoute une balise `<img>` vers l’image, avec une largeur de 200 px.

```cshtml
@* Index.cshtml, dans la boucle sur les films *@
<img src="~/images/@film.Affiche" style="width: 200px;" />
```

### Pièges

- Sans `enctype="multipart/form-data"`, `Form.Files` est vide et rien n’est téléversé.
- Le dossier (par exemple `wwwroot/images`) doit exister. Sinon le `FileStream` plante.
- Mets `film.Affiche` AVANT `SaveChangesAsync`, sinon le nom de fichier n’est pas enregistré.
- Le lien de l’image doit correspondre au dossier où tu enregistres. Le cours 8.1 utilise une constante `AppConstants.ImagePath` : si l’examen en fournit une, utilise-la.
