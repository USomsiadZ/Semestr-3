import random
# całkowite
def counting_sort(tab):
    mn,mx = min(tab),max(tab)
    count = [0] * (mx - mn + 1)
    for x in tab:
        count[x - mn] += 1
    return [i + mn for i in range(len(count)) for _ in range(count[i])]


def mediana_calkowite(tab):
    tab = counting_sort(tab)
    dl = len(tab)
    if dl % 2 == 0:
        return (tab[dl // 2 - 1] + tab[dl // 2]) / 2
    else:
        return tab[dl // 2]

# zmienno przecinkowe
def quick_select(tab,k):
    pivot = random.choice(tab)
    l = [el for el in tab if el < pivot]
    s = [el for el in tab if el == pivot]
    p = [el for el in tab if el > pivot]
    if k < len(l):
        return quick_select(l,k)
    if k < len(l) + len(s):
        return pivot
    return quick_select(p,k-len(l) - len(s))

def mediana_zmienno(tab):
    n = len(tab)
    if n % 2 == 1:
        return quick_select(tab, n // 2)
    return (quick_select(tab, n // 2 - 1) + quick_select(tab, n // 2)) / 2


wynik = mediana_calkowite([1,1,1,2,2,5,5,5])
print(wynik)
print(mediana_zmienno([1.5, 0.2, 3.7, 2.1]))
