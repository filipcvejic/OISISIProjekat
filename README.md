# OISISIProjekat

Projekat iz predmeta OISISI, školska 2026/2027. Informacioni sistem uprave sajma knjiga, rađen u C# (.NET 10).

## Tim

- Filip Cvejić (Student 1)
- Ognjen Kostadinović (Student 2)

## Ko je šta radio

### Kontrolna tačka 1 (modeli, serijalizacija, konzola)

Filip Cvejić:
- solution i projekti Core, ConsoleClient i WpfClient, .gitignore
- serijalizacija (ISerializable, Serializer)
- modeli Posetilac, StatusPosetioca, Kupovina, Izdavac i IzdavacAutor
- DAO klase za te modele
- PodaciSajma (učitavanje podataka i povezivanje entiteta)
- servisi PosetilacServis, KupovinaServis i IzdavacServis
- konzolni prikaz za posetioce, kupovine i izdavače, glavni meni i Program.cs

Ognjen Kostadinović:
- čuvanje podataka u fajlove (Storage) i folder Data
- modeli Adresa, Autor, Knjiga, KnjigaAutor i StavkaListeZelja
- DAO klase za te modele
- servisi AdresaServis, AutorServis i KnjigaServis
- pomoćne metode za unos u konzoli (Unos)
- konzolni prikaz za adrese, autore i knjige

### Kontrolna tačka 2 (WPF, 8.5 - 8.12)

Filip Cvejić:
- meni (File, Edit, Help), prozor sa spiskom izdavača i About
- status bar (naziv izabranog taba, datum i vreme)
- tabela posetilaca (PosetilacDTO, PosetilacController)
- čuvanje svih podataka pri zatvaranju i preko File > Save
- dodavanje, izmena i brisanje posetioca (DodajPosetioca, IzmeniPosetioca)
- dodavanje i izmena knjige (DodajKnjigu, IzmeniKnjigu)

Ognjen Kostadinović:
- glavni prozor sa tabovima i toolbar
- Observer za osvežavanje tabela i GlavniController
- tabele autora i knjiga (AutorDTO, KnjigaDTO, kontroleri)
- dodavanje, izmena i brisanje autora (DodajAutora, IzmeniAutora)
- brisanje knjige

## Pokretanje

Otvoriti OISISIProjekat.slnx u Visual Studiju, izabrati WpfClient (ili ConsoleClient za konzolnu verziju) kao startni projekat i pokrenuti. Podaci se čuvaju kao .txt fajlovi u folderu Data.
