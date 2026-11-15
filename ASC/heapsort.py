# Kopiec można mieć w tablicy
# rodzic i
# dziecko lewe 2*i + 1
# dziecko prawe 2*i + 2
# rodzic elementu (i-1)//2
# ostatni rodzic to n//2-1
def heapify(tab,n,i):
    naj = i
    lewy = 2*i + 1
    prawy = 2*i + 2
    if lewy < n and tab[lewy] > tab[naj]:
        naj = lewy
    if prawy < n and tab[prawy] > tab[naj]:
        naj = prawy
    if naj != i:
        tab[i],tab[naj] = tab[naj],tab[i]
        heapify(tab,n,naj)


def zbuduj_kopiec(tab):
    n = len(tab)
    # Budowanie kopca
    for i in range(n//2-1,-1,-1):
        heapify(tab,n,i)

def sortuj_kopiec(tab):
    n = len(tab)
    for i in range(n-1,0,-1):
        tab[0],tab[i] = tab[i],tab[0]
        heapify(tab,i,0)

if __name__ == "__main__":
    tab = [5, 2, 3, 1, 4]
    zbuduj_kopiec(tab)
    sortuj_kopiec(tab)
    print(tab)
