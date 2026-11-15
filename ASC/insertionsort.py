# Małe tablice
# Prawie posortowane



def insertionsort(tab):
    n = len(tab)
    for i in range(1,n):
        x = tab[i]
        j = i - 1
        while j >= 0 and tab[j] > x:
            tab[j + 1] = tab[j]
            j -= 1
        tab[j + 1] = x
    return tab

        
    


if __name__ == "__main__":
    tab = [5, 2, 3, 1, 4]
    print(insertionsort(tab))

    