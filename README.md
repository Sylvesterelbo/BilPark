BilPark - OOP og Avalonia
om projektet
Projektet handler om at lave et system til en bilpark med elbiler og elvarebiler. Jeg har arbejdet med objektorienteret programmering i C# og lavet en grafisk brugerflade i Avalonia, hvor man kan oprette køretøjer, beregne rækkevidde og overvåge deres batteri.
hvordan starter man programmet?
Der skal være installeret .NET 10 SDK på computeren. GUI projektet bruger .NET 10 og Core projektet bruger .NET 9.
1. Download eller clone repositoryet fra GitHub.
2. Åbn OOP-Opgave.slnx i Visual Studio 2026.
3. Vælg BilparkGUI.CSharp som startup project.
4. Tryk F5 for at starte programmet.
  
opgave 1 - oprettelse af køretøjer
Man kan vælge mellem en elbil og en elvarebil og indtaste registreringsnummer, batteriprocent, kilometerstand, batterikapacitet og forbrug. Ved en elvarebil kan man også indtaste last i kg.

Jeg bruger indkapsling og properties til at validere værdierne. Hvis man f.eks skriver 150 i batteriprocent, bliver der kastet en exception som bliver fanget og vist i brugerfladen.
opgave 2 - arv og polymorfi
ElBil og ElVareBil arver fra den abstrakte klasse Koeretoj. Begge klasser har deres egen implementation af BeregnRækkevidde(). Elvarebilen tager også højde for hvor meget last den har.

Man kan vælge et køretøj i listen og trykke på beregn rækkevidde. Jeg bruger DataTemplates til at vise forskellige oplysninger alt efter typen af køretøj.
opgave 3 - generics og MVVM
Jeg bruger IRepository<T> og GenericRepository<T> til at holde styr på køretøjerne. Repositoryet har metoder til at tilføje, hente, slette og filtrere objekter.

GUI'en er bygget op med MVVM, hvor MainWindow står for det visuelle og MainViewModel står for logikken. En ObservableCollection sørger for at listen bliver opdateret når man tilføjer eller sletter et køretøj. Jeg bruger RelayCommand fra CommunityToolkit.Mvvm til knapperne.

Jeg har brugt en ListBox istedet for en DataGrid. DataGrid er nævnt specifikt i opgave 3, så det er en forskel fra opgavebeskrivelsen.
opgave 4 - callbacks og overvågning
Når man trykker på start overvågning, bliver der holdt øje med køretøjernes batteriprocent ved oprettelse, sletning og simulation. Jeg bruger et event med Action<string> og et lambda udtryk til at finde køretøjer med under 15% batteri.

Hvis et køretøj har for lidt batteri, bliver der vist en advarsel og status teksten skifter til rød.
opgave 5 - async og trådsikkerhed
Simulationen kører med Task og async/await. Hvert køretøj mister 1 procentpoint batteri cirka hvert andet sekund.

Jeg bruger lock til at beskytte køretøjernes data, repositoryets liste og den fælles forbrugstæller. Dispatcher.UIThread.InvokeAsync bruges til at opdatere brugerfladen på UI tråden. Simulationen kan stoppes med en CancellationToken.
projektets opbygning
- BilPark.Core - modeller, interfaces, repository og services.
- BilparkGUI.CSharp - Avalonia brugerfladen, Views og ViewModels.
- OOP-Opgave - konsolopgaverne, hvis de er med i repositoryet.
GUI projektet refererer til BilPark.Core, så logikken ikke behøver at ligge direkte i brugerfladen.
hvordan kan man teste det?
1. Start programmet. Der er allerede 3 test køretøjer.
2. Opret en elbil og en elvarebil med gyldige oplysninger.
3. Prøv at oprette et køretøj med 150% batteri og se fejlbeskeden.
4. Vælg et køretøj og tryk på beregn rækkevidde.
5. Start overvågning og derefter simulation. Testvarebilen starter med 18% batteri og kommer under 15% efter cirka 8 sekunder.
6. Stop simulationen og prøv at slette et køretøj.

OOP opgaver - bilpark
om projektet
Projektet er en konsol applikation lavet i C#, hvor man kan holde styr på en bilpark med elbiler og elvarebiler. Formålet med opgaverne er at arbejde med objektorienteret programmering og bruge de forskellige OOP begreber i et samlet program.
hvordan man starter programmet
Man skal have .NET 9 SDK eller en nyere kompatibel SDK installeret. Konsolprojektet bruger også BilPark.Core, så det er vigtigt at hente hele repositoryet og ikke kun konsol mappen.

I Visual Studio åbner man OOP-Opgave.slnx, vælger OOP-Opgave som startup project og trykker Ctrl + F5.

opgave 1 - klasser og indkapsling
Jeg bruger en klasse der hedder Koeretoj, som indeholder registreringsnummer, batteriprocent og kilometerstand. Felterne er private og tilgås gennem properties. Hvis man f.eks skriver 150 i batteriprocent, bliver der kastet en exception som bliver fanget og vist i konsollen.
opgave 2 - arv og polymorfi
ElBil og ElVarebil arver fra den abstrakte klasse Koeretoj. Begge har deres egen implementation af BeregnRækkevidde(), da varebilens last også påvirker forbruget.

Der er også overloading af BeregnLadetid(), hvor man kan beregne ladetiden med eller uden en bestemt temperatur.
opgave 3 - interfaces og generics
Jeg bruger IRepository<T> og GenericRepository<T> til at holde styr på køretøjerne. Repositoryet har metoder til at tilføje, hente, slette og filtrere data. I konsol menuen kan man blandt andet søge efter et registreringsnummer og filtrere biler med over 70% batteri. Sletning findes i repositoryet, men har ikke sit eget menu punkt.
opgave 4 - callbacks og events
Her bruger jeg Action<string> til at sende advarsler og Func<Koeretoj, bool> til at bestemme hvilke køretøjer der skal gives en advarsel for. Ved at vælge batterikontrol i menuen bliver der vist en advarsel for biler med under 15% batteri.
opgave 5 - async og multithreading
Batteri simulationen bruger Task.Run, async og await til at sænke batteriet med 1 procentpoint hvert andet sekund, imens man stadig kan bruge menuen.

Der er også en demo hvor 10 tasks opdaterer den samme energi tæller. Her bruges lock så flere tasks ikke ændrer tælleren på samme tid. Når programmet lukkes bruges en CancellationToken til at stoppe simulationerne.
menuen
  valg   funktion
  1      opret elbil
2      opret elvarebil
3      vis alle køretøjer
4      søg efter registreringsnummer
5      filtrer køretøjer med over 70% batteri
6      kontroller batteri under 15%
7      beregn ladetid
8      start batteri simulation
9      multithreading demo
0      afslut programmet
test af programmet
Der er allerede to test køretøjer når programmet starter, så man ikke behøver oprette nogen selv.
- vælg 3 for at se køretøjerne
- vælg 4 og søg efter AB12345
- vælg 6 for at se en advarsel for varebilen CD54321
- prøv at oprette en bil med 150% batteri for at teste fejl håndteringen
- vælg 7 og indtast et registreringsnummer, ladeeffekt og temperatur
- vælg 8 for at se batteriet falde
- vælg 9 for at teste den fælles tæller, den stiger med 10 hver gang
- vælg 0 for at afslutte
