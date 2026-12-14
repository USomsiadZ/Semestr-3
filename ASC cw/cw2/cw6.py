# Można iść tylko w góre
# Kosodrzewina 1500 - 1800
# Jednostajne nachylenie
# Output: Długość szlagu biegnącego przez kosodrzewine

LO,HI = 1500,1800
def kosodrzewina(tab):
    suma = 0
    for i in range(len(tab) - 1):
        x1,h1 = tab[i]
        x2,h2 = tab[i + 1]
        if h1 == h2:
            if LO <= h1 <= HI:
                suma += x2 - x1
        else:
            dol = max(h1,LO)
            gora = min(h2,HI)
            if dol < gora:
                #   przebyta w pasie / calosc  * dystans
                #   Dostajemy proporcje dystansu
                suma += (gora - dol) / (h2-h1) * (x2-x1)
    return suma

wynik = kosodrzewina(
    [
        (0, 1000),
        (1, 1200),
        (2, 1400),
        (4, 1700),
        (5.5, 1790),
        (7, 1790),
        (9, 1850),
        (10, 2000),
    ]
)
# 4,(6) od 2,(6) do 7,(3)