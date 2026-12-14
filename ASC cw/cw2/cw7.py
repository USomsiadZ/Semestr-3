# dla każdej pary (i < j) liczymy inwersje: wcześniejsza wartość większa od późniejszej
def proste(tab):
    licznik = 0
    for i in range(len(tab)):
        for j in range(i + 1,len(tab)):
            if tab[i] > tab[j]:
                licznik += 1
    return licznik

# Robimy normalny merge sort a gdy łączymy to if lewy > prawy to dodajemy len(lewy) - i
def mergesort(tab):
    if len(tab) <= 1:
        return tab, 0
    srodek = len(tab) // 2
    l, inw_l = mergesort(tab[:srodek])
    p, inw_p = mergesort(tab[srodek:])
    w = []
    licznik = inw_l + inw_p  # inwersje wewnątrz połówek
    i = j = 0
    while i < len(l) and j < len(p):
        if l[i] <= p[j]:  # równe to nie inwersja
            w.append(l[i])
            i += 1
        else:
            w.append(p[j])
            licznik += len(l) - i  # wszystkie pozostałe z lewej są większe
            j += 1
    w += l[i:]
    w += p[j:]
    return w, licznik
# O(n log n)


if __name__ == "__main__":
    tab = [5, 3, 1, 8, 6, 4, 7, 2]
    print(proste(tab))  # 14
    print(mergesort(tab)[1])  # 14
