############################
def algorytm1(tab) -> tuple:
    if len(tab) <= 3:
        return check_all(tab)

    srodek = len(tab) // 2
    x_srodek = tab[srodek][0]
    lewa = algorytm1(tab[:srodek])
    prawa = algorytm1(tab[srodek:])
    if lewa[0] <= prawa[0]:
        wynik = lewa
    else:
        wynik = prawa

    pas = []
    for punkt in tab:
        if (punkt[0] - x_srodek) ** 2 <= wynik[0]:
            pas.append(punkt)
    nowy = check_all(pas)

    if nowy[0] < wynik[0]:
        wynik = nowy

    return wynik
############################