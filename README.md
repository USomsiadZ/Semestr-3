<p align="center"><img src="img/sortowania.gif" width="100%" alt="Semestr 3. Słupki na tle gór układają się kolejno przez bubblesort, insertionsort, selectionsort i heapsort"></p>

Zadania i notatki z 3. semestru na Wydziale Informatyki Politechniki Białostockiej: algorytmy w Pythonie, wzorce projektowe w C# i zapytania w Oracle SQL.

Animacje powstały z uruchomienia kodu z tego repozytorium. Powyżej kolejne sortowania z folderu [ASC](ASC).

| Folder | Co w nim jest |
| --- | --- |
| [ASC](ASC) | sortowania i drzewo BST |
| [ASC lab](ASC%20lab) | większe zadania z algorytmów |
| [ASC cw](ASC%20cw) | zadania z ćwiczeń |
| [ZTP](ZTP) | wzorce projektowe w C# |
| [SQL](SQL) | zapytania i własna baza do ćwiczeń |

## Algorytmy

### Gdzie rozwiesić hamak?

W lesie trzeba znaleźć dwa najbliższe drzewa. Zamiast porównywać każde z każdym, algorytm dzieli las na pół, szuka w obu częściach, a na końcu sprawdza tylko wąski pas przy granicy. Technika „dziel i zwyciężaj”, wersja rekurencyjna i iteracyjna: [kod](ASC%20lab/2%20Dziel%20i%20zwyciezaj/python.py).

<p align="center"><img src="img/hamak.gif" width="100%" alt="Las dzielony na coraz mniejsze części, aż zostaje para najbliższych drzew połączona hamakiem"></p>

### Książka telefoniczna, która sama się wyważa

Abonenci leżą w drzewie AVL. Po każdym wstawieniu drzewo w razie potrzeby się obraca, dlatego wyszukiwanie zawsze jest szybkie, w czasie `O(log n)`: [kod](ASC%20lab/4%20Drzewa/python.py).

<p align="center"><img src="img/avl.gif" width="100%" alt="Do drzewa AVL trafiają kolejne imiona, a rotacje utrzymują jego równowagę"></p>

### Pozostałe laboratoria

- **Największy spójny fragment ciągu**, trzy rozwiązania: `O(n³)`, `O(n²)` i `O(n)`: [kod](ASC%20lab/1/python.py).
- **Kradzione nie tuczy**, czyli pakowanie puszek do rur tak, żeby były jak najcenniejsze: [kod](ASC%20lab/3%20Programowanie%20dynamiczne/python.py).

## Wzorce projektowe

| Ćwiczenie | Wzorzec | Zadanie |
| --- | --- | --- |
| [Ztp01](ZTP/Ztp01) | Singleton, Multiton, Object Pool | połączenia z nazwanymi bazami danych |
| [Ztp02](ZTP/Ztp02) | Factory Method | tabela z komórkami różnych typów |
| [Ztp03](ZTP/Ztp03) | Builder | rysunek składany z łańcucha poleceń |
| [Ztp04](ZTP/Ztp04) | Proxy | uprawnienia i cache dla serwisu wiadomości |
| [ztp05](ZTP/ztp05) | Composite | zadania i grupy zadań w jednym drzewie |
| [ztp6](ZTP/ztp6) | Decorator | ponawianie, logowanie i limity wysyłki |
| [ztp7](ZTP/ztp7) | State | stany zamówienia, od utworzenia do wysyłki |

Większy projekt z tego przedmiotu: [Notatki i zadania](https://github.com/LivyyX/NotesAndTasksApp).

## SQL

Zapytania od prostych, przez grupowanie i podzapytania, po perspektywy. [Makieta](SQL/makieta) stawia bazę Oracle z fikcyjnymi danymi, na której można je uruchomić.

```mermaid
erDiagram
    DZIAL ||--o{ PRACOWNIK : zatrudnia
    PRACOWNIK_PERSONALIA ||--|| PRACOWNIK : opisuje
    PRACOWNIK ||--o{ DOSTAWA : przyjmuje
    DOSTAWCA ||--o{ DOSTAWA : realizuje
    PRODUKT ||--o{ DOSTAWA : dotyczy
    TOWAR ||--o{ TOWAR_SKLAD : ma
    PRODUKT ||--o{ TOWAR_SKLAD : wchodzi
    TOWAR ||--o| PRODUKCJA : powstaje
    PRODUKCJA ||--o{ PRACOWNIK_PRODUKCJA : angazuje
    PRACOWNIK ||--o{ PRACOWNIK_PRODUKCJA : pracuje
    KLIENT ||--o{ ZAMOWIENIE : sklada
    PRACOWNIK ||--o{ ZAMOWIENIE : obsluguje
    ZAMOWIENIE ||--o{ ZAMOWIENIE_SZCZEGOLY : zawiera
    TOWAR ||--o{ ZAMOWIENIE_SZCZEGOLY : obejmuje
```

## Uruchomienie

```bash
python3 ASC/heapsort.py
cd "ASC lab/4 Drzewa" && python3 python.py
```

Laboratoria czytają pliki z danymi ze swojego folderu, więc uruchamiaj je z jego wnętrza.
