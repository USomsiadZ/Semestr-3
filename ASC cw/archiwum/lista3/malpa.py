# Szympans je banany. Zjedzenie jednego owocu zajmuje mu minutę (je po jednym na raz).
# Wiadomo, że każdy z bananów psuje się po pewnym czasie, a szympans chce spożyć jak najwięcej
# świeżych bananów – zepsutych nie rusza. Zaproponuj możliwie efektywny algorytm, który mając
# zadane n bananów (1<=n<=1000000), z których i-ty owoc psuje się po bi minutach (1<=bi<=1000),
# wyznaczy optymalną kolejność jedzenia świeżych bananów, przy której szympans najbardziej się
# naje. W przypadku istnienia kilku optymalnych kolejności, algorytm może podać dowolne z nich.
# Dla przykładowych danych:
# 1, 5, 4, 1, 3 //czasy ważności (w minutach) pięciu bananów (numeracja od 1 do 5)
# Wynikiem są cztery kolejno jedzone banany o numerach:
# 1 3 5 2 //nie jest możliwe, by szympans zjadł wszystkie 5 bananów, czemu?


# Nawet jesli malpa nie zje banana to czas rosnie
# Brak numeracji bananow od 1
# def malpa(tab):
#     tab = sorted([(tab[i],i + 1) for i in range(len(tab))])
#     for i in range(len(tab)):
#         if tab[i][0] > i:
#             print(tab[i])


# Zwykle sortowanie a nie sortowanie przez zliczanie
def malpa(tab):
    tab = sorted([(tab[i], i + 1) for i in range(len(tab))])
    czas = 0
    for termin,numer in tab:
        if termin > czas:
            print(numer)
            czas += 1


def malpa2(tab):
    # tab = sorted([(tab[i], i + 1) for i in range(len(tab))])
    kubelki = [[] for _ in range(1001)]
    for i in range(len(tab)):
        kubelki[tab[i]].append(i+1)
    czas = 0
    for termin in range(1,1001):
        for numer in kubelki[termin]:
            if termin > czas:
                print(numer)
                czas += 1

tab = [1,5,4,1,3]
malpa(tab)
