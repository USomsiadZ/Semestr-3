# WARIANT B
# 1. Napisz program realizujący książkę telefoniczną w strukturze drzewa AVL
# Program ma umożliwiać wykonanie następujących operacji:
# a) wstawienie nowego abonenta wraz z numerami telefonów tego abonenta. Porządek
# symetryczny drzewa jest wyznaczony przez porządek leksykograficzny na danych
# abonenta. Dane abonenta to: nazwisko i imię (albo nazwa firmy), adres abonenta. Jeśli
# dwóch abonentów nie rozróżnia nazwisko i imię , to o kolejności danych decyduje adres.
# Zakładamy, że nie ma dwóch abonentów o tym samym imieniu i nazwisku oraz adresie,
# b) usunięcie abonenta wraz z jego numerami telefonów
# c) wyszukanie numeru (numerów) telefonu po podaniu danych abonenta (nazwisko i imię
# oraz adres), uwzględnienie komunikatu : Brak abonenta .......
# d) zapis aktualnej zawartości słownika do pliku (zapisywanie abonentów wraz z danymi).
# Format danych w pliku proszę ustalić samodzielnie.
# e) odczyt danych z pliku i wstawienie danych do drzewa AVL
# 2. Przygotuj plik do testów – co najmniej 100 abonentów wraz z danymi
# 3. Przetestowanie poprawności zaimplementowanych operacji i ustalenie ich złożoności
# czasowej

PLIK_WE = "TEL_in_B_1_Parzych.txt"
PLIK_WY = "TEL_out_B_1_Parzych.txt"

licznik = 0   
rotacje = 0   


class Node:
    def __init__(self, key, numery):
        self.key = key              # (nazwisko_imie, adres)
        self.numery = list(numery)  # ['600100200', '857441122']
        self.left = None
        self.right = None
        self.wysokosc = 0


def wysokosc(node):
    if node is None:
        return -1
    return node.wysokosc


def aktualizuj(node):
    node.wysokosc = 1 + max(wysokosc(node.left), wysokosc(node.right))


def waga(node):
    return wysokosc(node.left) - wysokosc(node.right)


def rotacja_w_prawo(B):
    global rotacje
    rotacje += 1
    A = B.left
    B.left = A.right  
    A.right = B
    aktualizuj(B)        
    aktualizuj(A)
    return A             


def rotacja_w_lewo(B):
    global rotacje
    rotacje += 1
    A = B.right
    B.right = A.left     
    A.left = B
    aktualizuj(B)
    aktualizuj(A)
    return A


def wywaz(node):
    aktualizuj(node)
    w = waga(node)
    if w == 2:                              
        if waga(node.left) < 0:             
            node.left = rotacja_w_lewo(node.left)
        return rotacja_w_prawo(node)        
    if w == -2:                             
        if waga(node.right) > 0:            
            node.right = rotacja_w_prawo(node.right)
        return rotacja_w_lewo(node)         
    return node        
    # O(1)


def search(root, key):
    global licznik
    while root is not None:
        licznik += 1                        
        if key == root.key:
            return root
        if key < root.key:
            root = root.left
        else:
            root = root.right
    return None
    # O(log n)


def insert(root, key, numery):
    global licznik
    if root is None:
        return Node(key, numery)            
    licznik += 1                            
    if key == root.key:                     
        for nr in numery:                   
            if nr not in root.numery:       
                root.numery.append(nr)
        return root
    if key < root.key:
        root.left = insert(root.left, key, numery)
    else:
        root.right = insert(root.right, key, numery)
    return wywaz(root)                      
    # O(log n)


def delete(root, key):
    global licznik
    if root is None:
        print(f"Brak abonenta: {key[0]}, {key[1]}")
        return None
    licznik += 1
    if key < root.key:
        root.left = delete(root.left, key)
    elif key > root.key:
        root.right = delete(root.right, key)
    else:
        # 0,1 dzieci
        if root.left is None:
            return root.right
        if root.right is None:
            return root.left
        # 2 dzieci
        nastepnik = root.right
        while nastepnik.left is not None:
            nastepnik = nastepnik.left
        root.key = nastepnik.key
        root.numery = nastepnik.numery
        root.right = delete(root.right, nastepnik.key)
    return wywaz(root)
    # O(log n)


def usun_abonenta(root, nazwisko_imie, adres):
    return delete(root, (nazwisko_imie, adres))


def szukaj_numerow(root, nazwisko_imie, adres):
    node = search(root, (nazwisko_imie, adres))
    if node is None:
        print(f"Brak abonenta: {nazwisko_imie}, {adres}")
    else:
        print(f"{nazwisko_imie}, {adres}: {', '.join(node.numery)}")


def inorder(root, plik):
    if root is None:
        return
    inorder(root.left, plik)
    nazwisko_imie, adres = root.key
    plik.write(f"{nazwisko_imie};{adres};{','.join(root.numery)}\n")
    inorder(root.right, plik)
    # O(n)


def zapis(root, nazwa=PLIK_WY):
    with open(nazwa, "w") as plik:
        inorder(root, plik)
    # O(n)


def odczyt(nazwa=PLIK_WE):
    root = None
    with open(nazwa) as plik:
        for linia in plik:
            nazwisko_imie, adres, numery = linia.strip().split(";")
            root = insert(root, (nazwisko_imie, adres), numery.split(","))
    return root
    #O(n log n)


def main():
    root = odczyt()

    root = insert(root, ("Nowak Anna", "Supraśl, ul. Wiejska 12"), ["700800900"])
    root = insert(root, ("Woźniak Magdalena", "Supraśl, ul. Zwierzyniecka 4"), ["711222333"])
    
    root = usun_abonenta(root, "Woźniak Magdalena", "Supraśl, ul. Zwierzyniecka 4")
    root = usun_abonenta(root, "Kowalski Jan", "Białystok, ul. Lipowa 5")
    root = usun_abonenta(root, "Kowalski Jan", "Łapy, ul. Polna 3")
    
    szukaj_numerow(root, "Nowak Anna", "Supraśl, ul. Wiejska 12")
    szukaj_numerow(root, "Woźniak Magdalena", "Supraśl, ul. Zwierzyniecka 4")
    szukaj_numerow(root, "Kowalski Jan", "Łapy, ul. Polna 3")

    zapis(root)
    print(f"Licznik operacji elementarnych: {licznik}, rotacje: {rotacje}")


if __name__ == "__main__":
    main()
# O(nlog n)
