# Dodawanie zwierząt do ewidencji

- **Przypadek na diagramie**: "*Dodaj zwierzę do ewidencji*"
- **Powiązane user-story**: `US-06`
- **Aktor**: Pracownik schroniska
- **Warunki wstępne:** *Pracownik schroniska* jest zalogowany na konto stworzone przez *Administratora*.

#### Scenariusz główny:
1. *Pracownik* wybiera opcję "Dodaj zwierzę"
2. Aplikacja webowa (*System*) wyświetla formularz.
3. *Pracownik* wpisuje dane bowiązkowe (gatunek, imię lub oznaczenie, data przyjęcia, płeć) i opcjonalne (rasa, wiek, opis, numer chipa).
4. *Pracownik wybiera* "Potwierdź".
5. *System* waliduje dane, nadaje unikalny numer ewidencyjny i zapisuje zwierzę w bazie ze statusem „Przyjęte”.
6. *System* wyświetla kartę nowego zwierzęcia.
   
#### Scenariusz alternatywny:
- 5a. **Brak pola obowiązkowego**: *System* nie zapisuje zwierzęcia, zaznacza brakujące pola i wraca do kroku 3.
- 5b. **Numer chipa już istnieje w systemie**: System odrzuca zapis, informuje o konflikcie i wraca do kroku 3.
- 2-4a. **Anulowanie**: *Pracownik* wybiera "Anuluj", *System* odrzuca wpisane dane i wraca do listy zwierząt.

# Przeglądanie katalogu

- **Przypadki na diagramie**: „Przeglądaj katalog zwierząt”, „Filtruj katalog” (`extend`)
- **Powiązane user stories**: `US-15` (główne), `US-16` (filtrowanie, `extend`)
- **Aktorzy**: Odwiedzający; Adoptujący
- **Warunki wstępne**: brak. Katalog jest dostępny bez logowania.

#### Scenariusz główny
1. *Odwiedzający* otwiera katalog w aplikacji webowej.
2. *System* pobiera zwierzęta ze statusem „Do adopcji” i wyświetla je jako listę kart (zdjęcie, imię, gatunek, wiek).
3. *Odwiedzający* przegląda listę.
4. *Odwiedzający* wybiera kartę zwierzęcia.
5. *System* wyświetla stronę szczegółów (galeria, opis, informacja o szczepieniach tak/nie, przycisk „Umów wizytę”).

#### Scenariusze alternatywne
- 3a. **Filtrowanie („Filtruj katalog”):** *Odwiedzający* ustawia filtry (gatunek, wiek, płeć, rozmiar). *System* aktualizuje listę i liczbę wyników, a *Odwiedzający* wraca do kroku 3.
- 3a.1. **Brak wyników:** *System* wyświetla komunikat i opcję „Wyczyść filtry”.
- 5a. **Zwierzę przestało być dostępne** (np. ktoś złożył wniosek, gdy strona była otwarta): *System* wyświetla komunikat „niedostępne”.


# Składanie wniosku adopcyjnego

- **Powiązane user stories**: `US-20` (główny), `US-21` (śledzenie statusu, powiązane)
- **Przypadek na diagramie**: „Złóż wniosek adopcyjny”
- **Aktor**: Adoptujący
- **Warunki wstępne**:
  - *Adoptujący* ma konto i jest zalogowany.
  - Wybrane zwierzę ma status „Do adopcji”.

#### Scenariusz główny
1. *Adoptujący* na stronie szczegółów zwierzęcia wybiera „Złóż wniosek adopcyjny”.
2. *System* wyświetla formularz wniosku.
3. *Adoptujący* wpisuje dane kontaktowe, warunki mieszkaniowe i doświadczenie ze zwierzętami.
4. *Adoptujący* wybiera „Wyślij wniosek”.
5. *System* waliduje formularz i sprawdza, czy zwierzę jest nadal dostępne.
6. *System* zapisuje wniosek ze statusem „Złożony” i zmienia status zwierzęcia na „W trakcie adopcji”.
7. *System* potwierdza złożenie i pokazuje wniosek w widoku „Śledź status wniosku”.

#### Scenariusze alternatywne
- 1a. **Niezalogowany użytkownik:** *System* przekierowuje do logowania lub rejestracji, a po zalogowaniu wraca do kroku 1.
- 5a. **Niepełny formularz:** *System* wskazuje brakujące pola i wraca do kroku 3.
- 5b. **Zwierzę jest już w trakcie adopcji przez inną osobę:** *System* odrzuca wniosek i informuje o niedostępności zwierzęcia.

