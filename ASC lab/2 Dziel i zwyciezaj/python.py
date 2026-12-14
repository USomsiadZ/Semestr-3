# W kodowaniu rekurencyjnym
# Rozwiązanie każdego z wariantów zadań polega na:
# • zaprojektowaniu rozwiązania problemu określonego w opisie zadania, w
# oparciu o technikę „dziel i zwyciężaj”,
# • zaimplementowaniu opracowanego rozwiązania w postaci funkcji
# iteracyjnej oraz rekurencyjnej
# • określeniu pesymistycznej złożoności czasowej każdej z implementacji,
# • stwierdzeniu, czy zaproponowany algorytm jest możliwie
# najefektywniejszym rozwiązaniem postawionego problemu.

# D
# Wariant D – „Gdzie rozwiesić hamak”
# ASD, zestaw zadań nr 2, pracownia specjalistyczna, informatyka, studia stacjonarne
# J.Koszelew
# 4
# Hamak już kupiony, tylko gdzie go powiesić? Hamak nie za długi, ale na szczęście w lesie
# sporo drzew rośnie. Trzeba znaleźć dwa drzewa, które w lesie są położone najbliżej siebie.
# Napisz program, który:
# • wczyta współrzędne wszystkich drzew w lesie z pliku wejściowego
# GH_in_grupa_nazwisko.txt,
# • wyznaczy dwa drzewa położone najbliżej siebie,
# • zapisze wynik (numery drzew) do pliku wynikowego GH_out_grupa_nazwisko.txt.
# Wejście:
# W pierwszej linii pliku GH_in_grupa_nazwisko.txt jest zapisana jedna liczba naturalna n
# oznaczająca liczbę drzew (1 <= n <= 10^7). W kolejnych  n linijkach pliku znajdują się pary liczb
# całkowitych x, y oznaczające współrzędne kartezjańskie położenia poszczególnych drzew 1 <=
# x, y <= 10^7.
# Wyjście:
# W pierwszej linii pliku GH_out_grupa_nazwisko.txt znajduje się para liczb oddzielonych
# spacją oznaczająca współrzędne pierwszego drzewa z pary najbliższych drzew. W drugiej
# linii pliku znajduje się para liczb oddzielonych spacją oznaczająca współrzędne drugiego
# drzewa z pary najbliższych drzew. Jeżeli istnieje więcej niż jedna para najbliższych drzew, to
# wypisywana jest ta para, w której numery drzew (w sensie kolejności podawania ich
# współrzędnych w pliku wejściowym) są wcześniejsze leksykograficznie.
# Przykład
# GH_in_grupa_nazwisko.txt:
# 5
# 4 4
# 0 0
# 3 3
# 3 1
# 1 1
# GH_out_grupa_nazwisko.txt:
# 4 4
# 3 3

# znaleźć drzewa które są położone najbliżej
# algorytm najmniej odległych punktów


from random import randint
porownania = 0

def odczyt():
    """
    (x,y,i)
    """
    drzewa = []

    with open("GH_in_B_1_Parzych.txt", "r", encoding="utf-8") as plik:
        liczba_drzew = int(plik.readline())

        for i in range(liczba_drzew):
            x, y = map(int, plik.readline().split())
            drzewa.append((x, y, i + 1))

    return liczba_drzew, drzewa


def zapis(wynik):
    with open("GH_out_B_1_Parzych.txt", "w", encoding="utf-8") as plik:
        pierwsze_drzewo = wynik[1]
        drugie_drzewo = wynik[2]
        plik.write(f"{pierwsze_drzewo[0]} {pierwsze_drzewo[1]}\n")
        plik.write(f"{drugie_drzewo[0]} {drugie_drzewo[1]}\n")


def dist(p, q):
    dx = p[0] - q[0]
    dy = p[1] - q[1]
    return dx**2 + dy**2


def lepszy_wynik(a, b):
    """
    Zwraca wynik o niższych indeksie
    """
    global porownania
    if a[1] is None:
        return b
    if b[1] is None:
        return a
    porownania += 1

    klucz_a = (a[0], a[1][2], a[2][2])
    klucz_b = (b[0], b[1][2], b[2][2])

    return a if klucz_a <= klucz_b else b

# Check_all(tab) -> O(n^2)
# Check_all(tab,7) O(n)
def check_all(tab, k=None):
    """
    check_all -> [odleglosc, p1, p2]
    """
    wynik = (float("inf"), None, None)
    for i in range(len(tab)):
        # gdy k = 7 sprawdzamy 7 kolejnych elementów
        koniec = len(tab) if k is None else min(len(tab), i + k + 1)
        for j in range(i + 1, koniec):
            d = dist(tab[i], tab[j])
            p1, p2 = tab[i], tab[j]
            if p1[2] > p2[2]:
                p1, p2 = p2, p1
            wynik = lepszy_wynik(wynik, (d, p1, p2))
    return wynik


def algorytm(tab,tab_y) -> tuple:
    """
    tablica[nr punktu] = (x,y,i) -> (odleglosc, pierwszy punkt, drugi punkt)
    tab_y służy do przeszukania pasa
    """

    # Przypadek bazowy
    if len(tab) <= 3:
        return check_all(tab)

    # Podzial na pod-obszary
    indeks_sr = len(tab) // 2

    # Zachowujemy kolejność po sortowaniu aby móc porównaj następne 7 elementów
    lewe_numery = {p[2] for p in tab[:indeks_sr]}
    lewa_y = [p for p in tab_y if p[2] in lewe_numery]
    prawa_y = [p for p in tab_y if p[2] not in lewe_numery]

    lewy = algorytm(tab[:indeks_sr],lewa_y)
    prawy = algorytm(tab[indeks_sr:],prawa_y)

    wynik = lepszy_wynik(lewy, prawy)

    # Sprawdzenie wyników między obszarami
    pas = []
    for p in tab_y:
        global porownania
        porownania += 1
        if (p[0] - tab[indeks_sr][0]) ** 2 <= wynik[0]:
            pas.append(p)

    # Uzasadnienie faktu, e kroku w (*) wystarczy sprawdzi tylko siedem punktów [PDF strona 7]
    nowy = check_all(pas, 7)

    wynik = lepszy_wynik(wynik, nowy)
    return wynik
    # Filtrowanie tab_y: O(n)
    # Budowanie pasa: O(n)
    # Check-all(pas,7) O(n)
    # T(n) = 2*T(n/2)+O(n)
    # O(n) = nlogn


def iteracyjnie(tab, tab_y) -> tuple:
    """
    stos: (tab, tab_y, czy_dzieci_policzone)
    """
    stos = [(tab, tab_y, False)]
    wyniki = []

    while stos:
        tab, tab_y, dzieci_gotowe = stos.pop()

        # Przypadek bazowy
        if len(tab) <= 3:
            wyniki.append(check_all(tab))
            continue

        indeks_sr = len(tab) // 2

        if not dzieci_gotowe:
            lewe_numery = {p[2] for p in tab[:indeks_sr]}
            lewa_y = [p for p in tab_y if p[2] in lewe_numery]
            prawa_y = [p for p in tab_y if p[2] not in lewe_numery]

            stos.append((tab, tab_y, True))
            stos.append((tab[indeks_sr:], prawa_y, False))
            stos.append(
                (tab[:indeks_sr], lewa_y, False)
            )
            continue

        prawy = wyniki.pop()
        lewy = wyniki.pop()

        wynik = lepszy_wynik(lewy, prawy)

        # Sprawdzenie wyników między obszarami
        pas = []
        for p in tab_y:
            global porownania 
            porownania += 1
            if (p[0] - tab[indeks_sr][0]) ** 2 <= wynik[0]:
                pas.append(p)

        nowy = check_all(pas, 7)
        wynik = lepszy_wynik(wynik, nowy)
        wyniki.append(wynik)

    return wyniki[0]


def losowe_drzewa():
    # liczba_drzew = randint(2, 100)
    liczba_drzew = 5000
    tablica = []
    uzyte = set() # Bo szybsze niż []
    while len(tablica) < liczba_drzew:
        x = randint(1, 10**7)
        y = randint(1, 10**7)
        if (x, y) in uzyte:
            continue
        uzyte.add((x, y))
        tablica.append((x, y, len(tablica) + 1))
    return liczba_drzew, tablica


def sprawdz_duplikaty(tab): # n
    uzyte = set()

    for x, y, i in tab:
        if (x, y) in uzyte:
            raise ValueError(f"Duplikaty {x,y}")
        uzyte.add((x, y))

    return True


# D
def main():
    CZYTAJ_Z_PLIKU = False
    if CZYTAJ_Z_PLIKU == 1:
        liczba_drzew, tablica_drzew = odczyt()  # tablica_drzew[nr punktu] -> (x,y,i)
    else:
        liczba_drzew, tablica_drzew = losowe_drzewa()
    if liczba_drzew < 2:
        raise ValueError("Potrzebne są co najmniej dwa drzewa")
    if not sprawdz_duplikaty(tablica_drzew):
        raise ValueError("Duplikaty")

    tablica_drzew.sort() # O(n*log(n))
    tablica_y = sorted(tablica_drzew, key=lambda punkt: punkt[1]) # O(n*log(n))
    wynik = algorytm(tablica_drzew, tablica_y)
    odleglosc, (x1, y1, numer1), (x2, y2, numer2) = wynik
    print(f"{numer1}: {x1} {y1}\n{numer2}: {x2} {y2}")
    print(f"Licznik: {porownania}")
    wynik = iteracyjnie(tablica_drzew, tablica_y)
    zapis(wynik)
    odleglosc, (x1, y1, numer1), (x2, y2, numer2) = wynik
    print(f"{numer1}: {x1} {y1}\n{numer2}: {x2} {y2}")
    print(f"Licznik: {porownania}")


if __name__ == "__main__":
    main()
