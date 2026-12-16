# Aide-mémoire des méthodes jQuery essentielles

| Commandes | Effets | Exemple |
| :--- | :--- | :--- |
| `$(selecteur)` | Sélectionne des éléments HTML et retourne un objet jQuery (comme une collection/tableau). | `$("p").css("color", "blue");` |
| `.text()` / `.text("val")` | Lit ou remplace le texte brut à l'intérieur d'un élément. | `let t = $("#titre").text();` |
| `.html()` / `.html("val")` | Lit ou remplace le contenu HTML interne (avec ses balises). | `$("#zone").html("<strong>Salut</strong>");` |
| `.val()` / `.val("val")` | Lit ou modifie la valeur d'un champ (`input`, `select`, `textarea`). | `let nom = $("#nom").val();` |
| `.attr("nom")` / `.attr("nom", "val")` | Lit ou modifie un attribut HTML (`href`, `src`, `id`, `data-*`, etc.). | `let lien = $("a").attr("href");` |
| `.prop("nom")` / `.prop("nom", true)` | Lit ou modifie une propriété d'état du DOM (`checked`, `disabled`, `selected`). | `let coche = $("#cb").prop("checked");` |
| `.addClass("classe")` | Ajoute une ou plusieurs classes CSS aux éléments sélectionnés. | `$("#boite").addClass("actif");` |
| `.removeClass("classe")` | Retire une ou plusieurs classes CSS aux éléments sélectionnés. | `$("#boite").removeClass("actif");` |
| `.toggleClass("classe")` | Ajoute la classe si elle est absente, la retire si elle est présente. | `$(this).toggleClass("selected");` |
| `.hasClass("classe")` | Vérifie si l'élément possède la classe (`true` ou `false`). | `if ($("#boite").hasClass("actif")) { ... }` |
| `.css("prop")` / `.css("prop", "val")` | Lit la valeur calculée d'une propriété CSS ou applique un style inline. | `$("#boite").css("background-color", "yellow");` |
| `.hide()` / `.show()` / `.toggle()` | Masque, affiche ou inverse l'affichage d'un élément. | `$("#panneau").toggle();` |
| `.on("event", handler)` | Attache un gestionnaire d'événement (avec délégation possible en 2e argument). | `$("#btn").on("click", function() { ... });` |
| `.off("event", handler)` | Retire un gestionnaire d'événement attaché précédemment. | `$("#btn").off("click");` |
| `.trigger("event")` | Déclenche manuellement un événement sur l'élément sélectionné. | `$("#btn").trigger("click");` |
| `.each(function(i, el))` | Parcourt chaque élément de la collection jQuery un par un. | `$("li").each(function() { console.log($(this).text()); });` |
| `.find("selecteur")` | Cherche les descendants qui correspondent au sélecteur à l'intérieur des éléments sélectionnés. | `$("#menu").find("a");` |
| `.parent()` / `.children()` | Récupère le parent direct ou les enfants directs des éléments sélectionnés. | `$(this).parent().addClass("ouvert");` |
| `.first()` / `.eq(index)` | Garde le premier élément ou l'élément à l'index donné dans un objet jQuery. | `$("tr").eq(0).addClass("entete");` |
| `.append("html")` / `.prepend("html")` | Insère du contenu à la fin ou au début à l'intérieur de l'élément. | `$("#liste").append("<li>Nouveau</li>");` |
| `.remove()` / `.empty()` | `.remove()` supprime l'élément du DOM ; `.empty()` vide seulement son contenu interne. | `$("#liste").empty();` |