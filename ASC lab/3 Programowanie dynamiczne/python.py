# Wariant A -
# „Kradzione nie tuczy”
# Robotnicy budowlani pracuj cy na placu przy hurtowni piwa zauwa yli, e magazyn
# hurtowni jest bardzo słabo pilnowany i bez problemu mo na z niego wynie puszki piwa.
# Tylko jak? Wpadli na genialny pomysł. Zauwa yli, e rury sanitarne, które mogli bez
# problemu przewozi przez bram hurtowni maj rednic niewiele wi ksz od rednic puszek
# piwa. Postanowili upakowa ka d z rur puszkami, a nast pnie wywie tak „obci one” rury
# z hurtowni.
# Ka da z puszek piwa miała znan cen , wi c fachowcy dbali te o to, aby w rurach znalazły
# si najcenniejsze z nich. Dla niepoznaki ka da rura miała nało one obustronne za lepki, aby
# stra nik nie zauwa ył jej wn trza. Spryt fachowców nie znał granic, wi c zadbali te o to, aby
# ka da z rur była maksymalnie upakowana, czyli suma wysoko ci puszek w rurze była równa
# wysoko ci całej rury. Wysoko puszek, które mogły by wło one do rury oraz wysoko rur
# jest z zało enia pewn całkowit pot g dwójki (2i
# , gdzie 1 i 1000).
# Nie jest to moralnie poprawne, ale napisz program, który:
# • po podaniu danych okre laj cych wysoko ci rur wyra onych wykładnikami pot g
# dwójki oraz danym asortymencie puszek, okre laj cym ich wysoko ci (równie w
# postaci wykładników pot g dwójki) oraz warto ci,
# • sprawdzi, czy mo liwe jest upakowanie wszystkich rur puszkami. Je eli sposobów
# upakowania b dzie kilka, to nale y wybra taki, który ma najwi ksz warto ł czn
# puszek.
# Wej cie
# W pierwszej linii pliku tekstowego KT
# in
# _
# _grupa
# _
# nazwisko.txt zapisana jest jedna liczba n -
# liczba puszek w magazynie n, która spełnia nierówno : 1 n 1000000. W nast pnych n
# liniach znajduj si dwójki liczb całkowitych nieujemnych i oraz w oddzielone spacj : i -
# wysoko puszki, w - warto puszki. Wiadomo, e wysoko jest pot g dwójki, zatem i jest
# wykładnikiem tej pot gi. Warto puszki w spełnia warunek w 10000. W kolejnej linii pliku
# znajduje si dodatnia liczba całkowita t okre laj ca, ile ró nych wysoko ci maj rury, którymi
# dysponuj fachowcy. W nast pnych t liniach zapisane s pary dodatnich liczb całkowitych
# oddzielonych pojedynczym odst pem. Pierwsza z tych liczb l jest wysoko ci rury (wła ciwie
# 1
# ASD, zestaw zada nr 3, pracownia specjalistyczna, informatyka, studia stacjonarne
# J.Koszelew
# wykładnikiem pot gi dwójki), natomiast druga liczba d oznacza liczb dost pnych rur tej
# wysoko ci. Zakładamy, e t 5000, a l 1000.
# Wyj cie
# W pliku KT
# out
# _
# _grupa
# _
# nazwisko.txt nale y wypisa napis NIE, je eli nie istnieje mo liwo
# upakowania wszystkich rur puszkami albo liczba całkowita równa maksymalnej, ł cznej
# warto ci puszek z wszystkich rur, o ile mo na nimi szczelnie wypełni wszystkie rury z
# podanego zestawu.
# Przykład
# KT
# 5
# 1 4
# 2 6
# 1 3
# 2 2
# 1 5
# 2
# 1 1
# 2 2
# in
# _
# _grupa
# _
# nazwisko.txt:
# KT
# 18
# out
# _
# _grupa
# _
# nazwisko.txt:

from random import randint


def odczyt():
    """
    puszki[nr] -> (wykładnik wysokości, wartość)
    rury[nr] -> (wykładnik wysokości, liczba rur)
    """
    puszki = []
    rury = []

    with open("KT_in_B_1_Parzych.txt", "r", encoding="utf-8") as plik:
        liczba_puszek = int(plik.readline())
        for _ in range(liczba_puszek):
            wysokosc, wartosc = map(int, plik.readline().split())
            puszki.append((wysokosc, wartosc))

        liczba_rodzajow_rur = int(plik.readline())
        for _ in range(liczba_rodzajow_rur):
            wysokosc, ile = map(int, plik.readline().split())
            rury.append((wysokosc, ile))

    return puszki, rury


def zapis(wynik):
    with open("KT_out_B_1_Parzych.txt", "w", encoding="utf-8") as plik:
        plik.write(f"{wynik}\n")


def losowe():
    """
    n - liczba puszek
    t - liczba roznych wysokosci
    """
    n = 500
    t = 3
    puszki_watosc_max = 3
    puszki_wysokosc_max = 3
    rury_wysokosc_max = 5
    rury_ilosc_max = 5

    puszki = [(randint(1, puszki_wysokosc_max), randint(0, puszki_watosc_max)) for _ in range(n)]

    rury = []
    uzyte = set()
    while len(rury) < t:
        wysokosc = randint(1, rury_wysokosc_max)
        if wysokosc in uzyte:
            continue
        uzyte.add(wysokosc)
        rury.append((wysokosc, randint(1, rury_ilosc_max)))
    return puszki, rury


# Duże tablice
# Brak stabilności
licznik = 0
def counting_sort(tab):
    global licznik
    if not tab:
        return []
    mn, mx = min(tab), max(tab)
    count = [0] * (mx - mn + 1)
    for x in tab:
        licznik += 1
        count[x - mn] += 1
    return [i + mn for i in range(len(count) - 1, -1, -1) for _ in range(count[i])]


def grupuj_puszki(puszki, max_k):
    """
    # k= 0    k=1       k=2
    # [[], [5, 4, 3], [6, 2]]
    """
    global licznik
    poziom = [[]for _ in range(max_k + 1)]
    for k,wartosc in puszki: #O(n)
        licznik += 1
        if k <= max_k:
            poziom[k].append(wartosc)
    for i in range(len(poziom)):
        poziom[i] = counting_sort(poziom[i])  # O(len(tab) * zakres wartosci puszek)
    return poziom 
    # O(n + k·W)


def grupuj_rury(rury, max_k):
    """
    Liczy ile jest rur na każdej wysokości
    [0, 1, 2]
    """
    global licznik
    potrzeba = [0] * (max_k + 1)  # O(k)
    for k, ile in rury:  # O(t)
        licznik += 1
        potrzeba[k] += ile
    return potrzeba
    # O(k + t)

def scal(a, b):
    """a, b posortowane malejąco -> jedna lista malejąca"""
    global licznik
    wynik = []
    i = j = 0
    while i < len(a) and j < len(b):
        licznik += 1
        if a[i] >= b[j]:
            wynik.append(a[i])
            i += 1
        else:
            wynik.append(b[j])
            j += 1
    wynik.extend(a[i:])
    wynik.extend(b[j:])
    return wynik

def zachlanny(puszki,rury):
    """
    puszki - (potega, koszt)
    rury - (potega, liczba rur)
    """
    global licznik
    max_k = max(k for k, _ in rury)         # k= 0    k=1       k=2
    poziom = grupuj_puszki(puszki, max_k)   # [[], [5, 4, 3], [6, 2]]
    potrzeba = grupuj_rury(rury, max_k)     # [0,    1,         2]
    wynik = 0
    z_dolu = []
    for k in range(max_k + 1):  # # O(k)
        licznik += 1
        bloki = scal(poziom[k], z_dolu)  # [5, 4, 3] # O(n)
        d = potrzeba[k] # ilosc potrzebnych rur
        if len(bloki) < d:
            return "NIE"
        wynik += sum(bloki[:d])  # d najcenniejszych do rur
        reszta = bloki[d:]  # [4, 3]
        z_dolu = [reszta[i] + reszta[i + 1] for i in range(0, len(reszta) - 1, 2)] #[7]
    return wynik
    # O(n + k*w) bo zal. t ≤ n
    # O(n + k*w + t)


# n liczba puszek
# t liczba rodzajow rur
# k najwiekszy wykladnik rury
# w zakres wartosci puszek

# Wysokość puszek jest równa potęgom dwójki od <1,1000>
# Wysokość rury jest potęgą dwójki, a jej wykładnik mieści się w przedziale od 1 do 1000.
# https://cez.wi.pb.edu.pl/pluginfile.php/23964/mod_resource/content/1/asdlab3%20%281%29.pdf
def main():
    CZYTAJ_Z_PLIKU = True
    if CZYTAJ_Z_PLIKU:
        puszki, rury = odczyt()
    else:
        puszki, rury = losowe()
    # puszki - (potega, koszt)
    #print(puszki)
    # rury - (potega, liczba rur)
    #print(rury)
    wynik = zachlanny(puszki,rury)
    print(f"Wynik: {wynik}")
    zapis(wynik)
    print(f"Licznik operaci elementarnych: {licznik}")

if __name__ == "__main__":
    main()
