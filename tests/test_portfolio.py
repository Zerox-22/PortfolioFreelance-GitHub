"""Tests de bout en bout du portfolio, dans un vrai navigateur (Chromium).

Usage :  python tests/test_portfolio.py https://zerox-22.github.io/PortfolioFreelance-GitHub/
Aucun message n'est réellement envoyé : les appels à Formspree sont interceptés.
"""
import json
import sys

from playwright.sync_api import sync_playwright, expect

URL = sys.argv[1] if len(sys.argv) > 1 else "https://zerox-22.github.io/PortfolioFreelance-GitHub/"
ATTENDUS = {"Tous": 11, "Jeux vidéo": 3, "Applications mobiles": 1, "Web": 1, "Outils": 5, "Création 3D": 1}
resultats = []


def verifier(nom, condition, detail=""):
    resultats.append((nom, bool(condition), detail))
    print(("OK    " if condition else "ECHEC ") + nom + (f"  ({detail})" if detail else ""))


def tester_filtres(page):
    for libelle, attendu in ATTENDUS.items():
        bouton = page.locator(".filters button", has_text=libelle)
        bouton.click()
        expect(bouton).to_have_attribute("aria-pressed", "true")
        nombre = page.locator("#projets .cards article").count()
        verifier(f"Filtre « {libelle} »", nombre == attendu, f"{nombre} projet(s), attendu {attendu}")
    autres = page.locator(".filters button[aria-pressed='true']").count()
    verifier("Un seul filtre actif à la fois", autres == 1, f"{autres} actif(s)")
    page.locator(".filters button", has_text="Tous").click()


def tester_lien_procopypaste(page):
    carte = page.locator("#projets .cards article").filter(has=page.get_by_role("heading", name="ProCopyPaste", exact=True))
    lien = carte.locator('a[href="https://drive.google.com/file/d/118Q6WXXW3-FkCkPq_pEONxQJqvF2NYUQ/view"]')
    verifier("Lien Google Drive ProCopyPaste", carte.count() == 1 and lien.count() == 1)


def tester_theme(page):
    bouton = page.locator("header button")
    avant = page.evaluate("document.documentElement.classList.contains('clair')")
    bouton.click()
    page.wait_for_timeout(300)
    apres = page.evaluate("document.documentElement.classList.contains('clair')")
    verifier("Le bouton change de thème", avant != apres)
    verifier("aria-pressed vaut true/false", bouton.get_attribute("aria-pressed") in ("true", "false"),
             repr(bouton.get_attribute("aria-pressed")))
    fond = page.evaluate("getComputedStyle(document.body).backgroundColor")
    verifier("Le fond de page suit le thème", (fond == "rgb(244, 246, 252)") == apres, fond)
    page.reload()
    page.wait_for_selector(".site")
    garde = page.evaluate("document.documentElement.classList.contains('clair')")
    site = page.evaluate("document.querySelector('.site').classList.contains('clair')")
    verifier("Le thème est conservé après rechargement", garde == apres and site == apres)
    page.locator("header button").click()   # remet le thème d'origine


def saisir(page, selecteur, valeur):
    """Remplit un champ puis le quitte, pour déclencher la validation Blazor (événement change)."""
    page.fill(selecteur, valeur)
    page.press(selecteur, "Tab")


def tester_formulaire(page):
    envois = []

    def intercepter(route):
        envois.append(route.request.post_data)
        route.fulfill(status=422, content_type="application/json",
                      body=json.dumps({"errors": [{"message": "detail technique"}]}))

    page.route("**/formspree.io/**", intercepter)
    form = page.locator("form.contact-form")
    envoyer = form.locator("button[type=submit]")
    messages = lambda: form.locator(".validation-message").all_inner_texts()

    envoyer.click()
    verifier("Champs vides refusés", len(messages()) == 3, " | ".join(messages()))

    saisir(page, "#contact-nom", "Testeur")
    saisir(page, "#contact-message", "Message de test automatisé.")
    for email in ("pas-un-email", "a@b"):
        saisir(page, "#contact-email", email)
        envoyer.click()
        verifier(f"E-mail « {email} » refusé", "Veuillez saisir un e-mail valide." in messages())

    verifier("Longueur maximale du nom", page.get_attribute("#contact-nom", "maxlength") == "100")

    saisir(page, "#contact-email", "testeur@exemple.fr")
    envoyer.click()
    page.wait_for_selector("form.contact-form [role=status]")
    statut = form.locator("[role=status]").inner_text()
    verifier("Formulaire valide envoyé une seule fois", len(envois) == 1, f"{len(envois)} envoi(s)")
    verifier("Pas de détail technique affiché", "detail technique" not in statut and "{" not in statut, statut)


def main():
    with sync_playwright() as p:
        navigateur = p.chromium.launch()
        page = navigateur.new_page()
        erreurs = []
        page.on("pageerror", lambda e: erreurs.append(str(e)))
        page.goto(URL)
        page.wait_for_selector(".filters button")
        tester_filtres(page)
        tester_lien_procopypaste(page)
        tester_theme(page)
        tester_formulaire(page)
        verifier("Aucune erreur JavaScript", not erreurs, "; ".join(erreurs))
        navigateur.close()

    echecs = [r for r in resultats if not r[1]]
    print(f"\n{len(resultats) - len(echecs)}/{len(resultats)} tests réussis")
    sys.exit(1 if echecs else 0)


if __name__ == "__main__":
    main()
