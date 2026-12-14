# Zaproponuj rekurencyjny i nierekurencyjny algorytm rozwiązania poniżej podanych problemów.
# Czy sposób zapisu algorytmu ma wpływ na złożoność czasową? Który sposób zapisania algorytmu
# wydaje się być bardziej naturalny i łatwiejszy w implementacji?
# a) problem znajdywania największego elementu w tablicy liczb
# b) problem znalezienia drugiej liczby Stirlinga
# c) problem wypisania w porządku rosnącym wszystkich liczb z drzewa BST*
# *Drzewo BST jest drzewem binarnym, które ma taką właściwość, że dla każdego węzła wszystkie elementy leżące w
# jego lewym poddrzewie są mniejsze od niego, a wszystkie leżące w prawym są większe
wynik = 0
def a_itr(tab):
    max = tab[0]
    for i in range(len(tab)):
        max = tab[i] if max < tab[i] else max
    return max

# wynik = a_itr([5,2,1,3,5,7,2])
def a_rek(tab, i=0):
    if len(tab) == 1:
        return tab[0]
    reszta = a_rek(tab[1:])
    return tab[0] if tab[0] > reszta else reszta

# wynik = a_rek([5,2,1,3,5,7,2])
# podział n elementów na k niepustych podziobrów
# S(n,k) = S(n-1,k-1) + k * S(n-1,k)
def b_rek(n,k):
    if n == k:
        return 1
    if k == 0 or k > n:
        return 0
    return k * b_rek(n-1,k) + b_rek(n-1,k-1)
# (4,2) = 7
# wynik = b_rek(4,2)
def b_itr(n,k):
    s = [[0] * (k+1) for _ in range(n+1)]
    s[0][0] = 1
    for i in range(1,n + 1): 
        for j in range(1,min(i,k) + 1):
            s[i][j] = j * s[i - 1][j] + s[i - 1][j - 1]
    return s[n][k]
wynik = b_itr(4, 2)

class Node:
    def __init__(self, key) -> None:
        self.key = key
        self.left = None
        self.right = None

def insert(root,key):
    if root is None:
        return Node(key)
    if key < root.key:
        root.left = insert(root.left,key)
    else:
        root.right = insert(root.right,key)
    return root

def create_drzewo(tab):
    root = None
    for i in tab:
        root = insert(root,i)
    return root

d = create_drzewo([50,30,20,50,20,10])

def c_rek(root):
    if root is None:
        return
    c_rek(root.left)
    print(root.key)
    c_rek(root.right)
wynik = c_rek(d)

def c_itr(root):
    return


print(wynik if wynik != None else "----")
