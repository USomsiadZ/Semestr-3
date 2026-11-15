def rekurencyjnie(n):
    if n == 0:
        return 1
    if n < 0:
        return 0
    wynik = 0
    for i in range(1,7):
        wynik += rekurencyjnie(n-i)
    return wynik

def iteracyjnie(n):
    wynik = [0] * (n + 1)
    wynik[0] = 1

    for i in range(1,n + 1):
        for j in range(1,7):
            if i - j >= 0:
                wynik[i] += wynik[i - j]
    return wynik[n]

# print(rekurencyjnie(4))
print(iteracyjnie(4))
# print(iteracyjnie(5))
# print(iteracyjnie(6))
# print(iteracyjnie(7))