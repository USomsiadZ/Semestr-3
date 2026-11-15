def countingsort(tab):
    if not tab:
        return []
    k = max(tab)
    licznik = [0] * (k + 1)
    for x in tab:
        licznik[x] += 1

    wynik = []
    for i in range(k + 1):
        for j in range(licznik[i]):
            wynik.append(i)
    return wynik


if __name__ == "__main__":
    tab = [5, 2, 3, 1, 4]
    print(countingsort(tab))
