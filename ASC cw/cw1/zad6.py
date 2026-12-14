# Podaj możliwe najefektywniejsze czasowo rozwiązanie problemu znajdywania różnicy zbiorów
# Przykład:
# Wejście: A={5, 3, 8, 7, 2, 6} Wyjście: A\B={5, 8}
# B={7, 6, 3, 4, 1, 2, 0, 9}
# a) zakres liczb to <0, 1018>
# b) zakres liczb to <-106, 106>

def roznica(A,B):
    C = []
    for a in A:
        if a not in B:
            C.append(a)
    return C
def roznica2(A,B):
    return [a for a in A if a not in B]


def mergesort2(tab):
    if len(tab) <= 1:
        return tab
    srodek = len(tab) // 2
    l = mergesort2(tab[:srodek])
    p = mergesort2(tab[srodek:])
    w = []
    i = j = 0
    while i < len(l) and j < len(p):
        if l[i] <= p[j]:
            w.append(l[i])
            i += 1
        else:
            w.append(p[j])
            j += 1
    return w + l[i:] + p[j:]

def roznica3(A,B):
    A = mergesort2(A)
    B = mergesort2(B)
    C = []
    j = 0
    for a in A:
        while j < len(B) and B[j] < a:
            j += 1
        if j == len(B) or B[j] != a:
            C.append(a)
    return C
# O(n log n)
f = roznica3([5, 3, 8, 7, 2, 6], [7, 6, 3, 4, 1, 2, 0, 9])
print(f)
f = roznica([5, 3, 8, 7, 2, 6], [7, 6, 3, 4, 1, 2, 0, 9])
print(f)

