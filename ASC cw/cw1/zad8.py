# Zadanie 8
# Dany jest ciąg n liczb całkowitych. Zaproponuj możliwie efektywny algorytm znajdujący w tym
# ciągu spójny podciąg o największej sumie elementów.
# Przykład ciągu (rozwiązanie pogrubione)
# -5 2 3 -6 5 0 -4 2 6 -1 -9 4 2

def najwieksza_suma(tab):
    max_suma = tab[0]
    pod_suma = 0
    start = 0
    koniec = 0
    j = 0
    for i in range(len(tab)):
        if pod_suma > max_suma:
            max_suma = pod_suma
            koniec = i
            start = j
        pod_suma += tab[i]
        if pod_suma < 0:
            j = i + 1
            pod_suma = 0

    return start,koniec,max_suma
print(najwieksza_suma([5,5,5,0,0,0,-100,6,6,6,6]))
print(najwieksza_suma([5,5,]))
