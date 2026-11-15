# Duże tablice
# Brak stabilności
def quicksort(tab):
    if len(tab) <= 1:
        return tab
    pivot = tab[-1]
    lewa = []
    srodek = []
    prawa = []
    for el in tab:
        if el < pivot:
            lewa.append(el)
        elif el > pivot:
            prawa.append(el)
        elif el == pivot:
            srodek.append(el)
    return quicksort(lewa) + srodek + quicksort(prawa)

if __name__ == "__main__":
    tab = [5, 2, 3, 1, 4]
    print(quicksort(tab))
