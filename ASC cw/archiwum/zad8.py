def algorytm(tablica):
    poczatek = koniec = 0
    best = tablica[0]
    for i in range(len(tablica)):
        suma = 0
        for j in range(i,len(tablica)):
            suma += tablica[j]
            if suma > best:
                best = suma
                poczatek = i;
                koniec = j;
    return poczatek,koniec


print(algorytm([1,2,3,0,-10,1,2,3,4]))