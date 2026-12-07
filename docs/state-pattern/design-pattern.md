# Wybór wzorca projektowego: Stan (State)

Wzorzec pochodzi z katalogu GoF: [Stan](https://refactoring.guru/pl/design-patterns/state).

## 1. Dlaczego ten wzorzec i gdzie działa w systemie

Wybrałem wzorzec projektowy **Stan (State)**, ponieważ zachowanie karty zwierzęcia zależy od jej aktualnego statusu, a po udanej operacji karta wymienia ten status na inny obiekt stanu.

* **Główne miejsce w systemie:** karta ewidencyjna zwierzęcia (`Animal`) i zmiana jej statusów (**US-06, US-07, US-20, US-22, US-23**).

## 2. Dlaczego wzorzec Stan?

Zachowanie zwierzęcia w systemie zależy bezpośrednio od tego, na jakim etapie aktualnie się znajduje, a przejścia między statusami mają konkretne ograniczenia:

| Aktualny status (`AnimalStatus`) | Dokąd można przejść | Warunki z wymagań |
| :--- | :--- | :--- |
| **Przyjęte** (`Admitted`) | `Quarantine`, `AvailableForAdoption`, `Deceased` | Pierwszy status po dodaniu zwierzęcia do bazy (**US-06**). |
| **Kwarantanna** (`Quarantine`) | `AvailableForAdoption`, `Deceased` | Czas izolacji przed wystawieniem do adopcji (**US-07**). |
| **Do adopcji** (`AvailableForAdoption`) | `AdoptionInProgress`, `Quarantine`, `Deceased` | Można go nadać tylko, jeśli zwierzę ma wpis o badaniu weterynaryjnym (**US-07**). Tylko te zwierzęta trafiają do publicznego katalogu (**US-15**). |
| **W trakcie adopcji** (`AdoptionInProgress`) | `AvailableForAdoption`, `Adopted`, `Deceased` | Złożenie wniosku blokuje zwierzę dla innych osób (**US-20**). Jeśli wniosek zostanie odrzucony, zwierzę wraca do statusu *Do adopcji* (**US-22**). |
| **Adoptowane** (`Adopted`) | *brak (stan końcowy)* | Po przekazaniu zwierzę znika z katalogu i nie da się go ponownie adoptować (**US-23**). |
| **Zmarłe** (`Deceased`) | *brak (stan końcowy)* | Zamyka historię zwierzęcia w systemie (**US-07**). |

### Dlaczego to najlepsze rozwiązanie

* **Brak plątaniny `if`-ów i `switch`-y:** bez tego wzorca każda metoda w klasie `Animal` (np. `MarkForAdoption`, `StartAdoption`, `RegisterHandover`) musiałaby sprawdzać, jaki aktualnie jest ustawiony `enum`. Przy tylu warunkach łatwo o pomyłkę, na przykład przepuszczenie adopcji zwierzęcia prosto z kwarantanny.
* **Łatwiejsza rozbudowa kodu:** każdy status to osobna klasa. Gdyby doszedł nowy status (np. *Zaginione* albo *Leczenie*), dopisuję nową klasę dziedziczącą po `AnimalStatus`, zamiast poprawiać warunki w istniejącym kodzie.
* **Prosta obsługa stanów końcowych:** klasa bazowa `AnimalStatus` domyślnie odrzuca wszystkie przejścia (`RejectTransition`). Dzięki temu w klasach `Adopted` i `Deceased` nie ma żadnych metod przejść. Każda próba zmiany statusu po adopcji albo zgonie kończy się odmową.
* **Brak powtarzania warunku o badaniu weterynaryjnym:** regułę z **US-07** (status *Do adopcji* wymaga badania) wrzucono raz do chronionej metody `TryMarkForAdoption` w klasie bazowej. Korzystają z niej zarówno `Admitted`, jak i `Quarantine`.
* **Historia zmian w jednym miejscu (US-07):** każda zmiana statusu musi zapisywać datę i autora. Metoda `ChangeStatus` w klasie bazowej robi to przy każdym przejściu: woła `Animal.SetStatus(newStatus, author)` i dopisuje wpis `StatusHistoryEntry` do listy.

## 3. Jak to działa przed wdrożeniem wzorca

Jedna klasa `Animal` trzyma status jako `enum`. Każda operacja sama sprawdza, czy przy tym statusie wolno ją wykonać. Reguła z **US-07** też siedzi w tej metodzie.

```csharp
public TransitionResult MarkForAdoption()
{
    if (status is not (AnimalStatusName.Admitted or AnimalStatusName.Quarantine))
        return RejectTransition(status, "AvailableForAdoption");

    if (!hasVeterinaryExam)
        return MissingExam();

    status = AnimalStatusName.AvailableForAdoption;
    return Success("AvailableForAdoption");
}
```

`StartAdoption`, `RegisterHandover` i oznaczenie zgonu mają własne, podobne warunki. Dla zwierzęcia o statusie `Admitted` przebieg wygląda tak:

1. Nowa karta ma status `Admitted`.
2. Wejście w kwarantannę jest dozwolone, więc pole dostaje wartość `Quarantine`.
3. `MarkForAdoption` widzi `Quarantine`, ale badania nie ma, więc pole `status` zostaje bez zmiany.
4. Po wpisaniu badania ta sama metoda ustawia `AvailableForAdoption`.
5. Złożenie wniosku ustawia `AdoptionInProgress`.
6. Odrzucenie wniosku wraca do `AvailableForAdoption`, a `RegisterHandover` ustawia `Adopted`.
7. Kolejne `StartAdoption` odpada na pierwszym warunku, bo statusem nie jest już `AvailableForAdoption`.

Wynik dla użytkownika jest poprawny. Sześć operacji powtarza jednak listę dozwolonych statusów. Dopisanie statusu *Zaginione* wymaga poprawki każdej z tych metod. Wystarczy pominąć jedną, żeby system przepuścił przejście, którego wymagania nie przewidują.

## 4. Jak to działa po wdrożeniu wzorca

`Animal` już nie pyta, jaki ma status. Każda operacja oddaje robotę aktualnemu obiektowi:

```csharp
public TransitionResult MarkForAdoption() => status.MarkForAdoption(this);
```

Na starcie tym obiektem jest `new Admitted()`. Dalej:

1. Wejście w kwarantannę trafia do `Admitted`. Ta klasa woła `ChangeStatus` z nowym obiektem `Quarantine`. `Animal.SetStatus` podmienia pole `status` i dopisuje `StatusHistoryEntry` (status, data, autor).
2. `MarkForAdoption` trafia już do `Quarantine`, a stamtąd do `TryMarkForAdoption`. Badania nie ma, więc metoda zwraca odmowę i nie woła `ChangeStatus`. W polu zostaje ten sam obiekt `Quarantine`.
3. Wpis badania ustawia tylko flagę `hasVeterinaryExam`.
4. Ponowne `MarkForAdoption` przechodzi sprawdzenie i wymienia obiekt na `AvailableForAdoption`.
5. Wniosek, odrzucenie i przekazanie idą tak samo: metodę wykonuje klasa bieżącego statusu i przy sukcesie wstawia następny obiekt.
6. Po przekazaniu w polu jest `Adopted`. Ta klasa nie ma własnego `StartAdoption`, więc działa `RejectTransition` z klasy bazowej. Obiekt statusu zostaje.
7. To samo dotyczy `Deceased`: klasa nie definiuje przejść, więc każdą kolejną operację odrzuca klasa bazowa.

Nowa reguła dochodzi w jednym miejscu. Zakaz adopcji bez badania jest tylko w `TryMarkForAdoption`, a korzystają z niego `Admitted` i `Quarantine`. Status końcowy nie potrzebuje listy zakazów: brak nadpisania oznacza odmowę.
