def selectionsort(tab):
    n = len(tab)
    for i in range(n - 1):
        minumum = i
        for j in range(i + 1,n):
            if tab[minumum] > tab[j]:
                minumum = j
        tab[minumum], tab[i] = tab[i], tab[minumum]
    return tab


if __name__ == "__main__":
    tab = [5, 2, 3, 1, 4]
    print(selectionsort(tab))
