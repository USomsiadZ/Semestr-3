wynik = 0
def rekurencyjny(n):
    if n == 0:
        return 1
    if n < 0:
        return 0
    return sum(rekurencyjny(n-k) for k in range(1,7))

#wynik = rekurencyjny(4)
def iter(n):
    t = [1] + [0] * 5
    for i in range(1, n + 1):
        t = [sum(t)] + t[:5]
    return t[0]






wynik = iter(4)
print(wynik)