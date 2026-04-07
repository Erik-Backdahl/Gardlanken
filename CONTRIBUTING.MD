# 🛠 Git-riktlinjer

## Innehåll
* [1. Issues och krav](#1-issues-och-krav)
* [2. Brancher](#2-brancher)
* [3. Commits](#3-commits)
* [4. Merge Requests (MR) och reviews](#4-merge-requests-mr-och-reviews)
* [5. Pipelines och CI/CD](#5-pipelines-och-cicd)

---

## 1. Issues och krav
Vi måste vara noga med våra Issues så att allt går att spåra.

* **Beskrivning:** `Varje issue ska ha en tydlig rubrik, en label (typ bug eller feature) och en person som är ansvarig (assignee).`

* **Estimering:** `Vi kör med story points på antingen huvud-issuen eller sub-tasks (inte båda).`

* **Automatisering:** Stäng inte issues manuellt! Skriv `Closes #N` i beskrivningsfältet när du skapar din Merge Request i GitLab, så stängs den automatiskt när vi mergar.

---

## 2. Brancher
Main-branchen är helig och ska alltid funka.

* **Main:** `Pusha aldrig direkt till main, det kommer vara spärrat. Allt går via Merge Requests.`

* **Namngivning:** Döp dina brancher efter vad du gör (beskrivande på engelska). Använd prefix följt av syfte, till exempel:
    * `feature/set-up-frontend`
    * `refactor/clean-up-unused-css`
    * `bug/user-details-missing`

* **Workflow:** Kör en rebase mot `main` innan du öppnar din MR så vi slipper merge-konflikter. Så här gör du
```bash:

git checkout din-branch
git fetch origin
git rebase origin/main
git push origin din-branch --force
```

* **Städning:** `Ta bort din branch när den är färdigmergad.` 
`Tips: Under Merge Options i GitLab kan du bocka i "Delete source branch when merge request is accepted" så sköts det automatiskt.`


## 3.Commits 
Vi kör enligt Conventional Commits för att ha en snygg historik. Använd dessa prefix:

* `Feat:    Nya funktioner` 
* `fix:     För buggfixar`
* `docs:    För dokumentation`
* `chore:   För småfix och underhåll`
* `test:    När du lägger till tester`
* `Språk:   Kör på engelska i alla commit-meddelanden.`
* `Viktigt: Committa ofta och i mindre bitar. Referera gärna till issue-numret i meddelandet, t.ex: fix: handle api timeout (#42)`

## 4. Merge Requests  
(MR) och reviewsVi ska granska varandras kod för att lära oss och hålla kvaliteten uppe.

*   **Reviews:**        `Man mergar aldrig sin egen kod. Minst en annan person i teamet måste ge en "approval" först.`
*   **Beskrivning:**    `Beskriv alltid vad du har gjort i din MR och hur man kan testa det.`
*   **Status:**        `Om pipelinen lyser rött får man absolut inte merga. Fixa felet först så vi alltid har en grön main.`


## 5. Pipelines och CI/CD
Pipelinen är allas ansvar.

* **Bevakning:** `Håll koll på din pipeline efter att du har pushat. Om den failar är det prio ett att fixa det innan man gör något annat`

* **Ändringar:** Om ni behöver ändra något i `.gitlab-ci.yml,` snacka med Mohamed (DevOps-ansvarig). Är jag inte tillgänglig kontaktas scrummastern för pågående sprint. Om ingen av dem kan hjälpa, vänd dig till någon i gruppen som har koll på CI/CD – men ändra aldrig på egen hand utan att ha pratat med någon först.


