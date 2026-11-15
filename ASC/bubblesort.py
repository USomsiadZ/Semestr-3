def bubblesort(tab):
    n = len(tab)
    for i in range(n - 1):
        for j in range(n - i - 1):
            if tab[j] > tab[j+1]:
                tab[j], tab[j + 1] = tab[j + 1], tab[j]
    return tab


if __name__ == "__main__":
    tab = [5, 2, 3, 1, 4]
    print(bubblesort(tab))
