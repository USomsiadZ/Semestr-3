# Ziemia weszła w konflikt z obcą cywilizacją, która posiada wyjątkowo niebezpieczną broń mogącą
# zniszczyć naszą planetę. Kapitan kosmicznego statku „Enterprise” ma za zadanie unieszkodliwić
# wroga. Posiada on rozmieszczenie baz nieprzyjaciela i planuje im przeszkodzić. W tym celu
# zostanie użyta nowatorska broń nadprzestrzenna, która niszczy obiekty położone dokładnie w
# pewnej, zadanej odległości. Mając do dyspozycji współrzędne baz nieprzyjaciela należy wyznaczyć
# optymalny punkt ulokowania broni (o współrzędnych całkowitych), by unieszkodliwić jak
# najwięcej baz. Dzięki swoim nadzwyczajnym umiejętnościom algorytmicznym możesz uratować
# ziemię!
# Przykład z rysunkiem:
# Wejście:
# 8 //8 baz nieprzyjaciela
# 2 3 //współrzędne x i y pierwszej bazy
# 6 9 //współrzędne x i y drugiej bazy
# 10 1 //itd.
# 11 2
# 1 5
# 7 6
# 4 6
# 8 7
# 10 //promień broni to 10
# Wyjście:
# 3 //da się zniszczyć 3 bazy nieprzyjaciela (punkty (10,1), (8,7) oraz (6,9) )
# 0 1 //jeśli broń umiejscowi się w punkcie (0, 1)
def dist(xy,ab):
    return (xy[0] - ab[0])**2 + (xy[1] - ab[1])**2
def strzal(promien,xy,ab):
    return dist(xy,ab) == promien**2
def konflikt(ilosc_baz,tab,promien):
    x = 0
    y = 0
    punkty = []
    min_x = min(b[0] for b in tab) - promien
    max_x = max(b[0] for b in tab) + promien
    min_y = min(b[1] for b in tab) - promien
    max_y = max(b[1] for b in tab) + promien
    
    for px in range(min_x,max_x + 1):
        for py in range(min_y,max_y + 1):
            trafione = []
            for b in tab:
                if strzal(promien,(px,py),b):
                    trafione.append(b)
            if len(trafione) > len(punkty):
                punkty = trafione
                x = px
                y = py
    return punkty,x,y


wynik = konflikt(4,[(1,2),(3,6),(2,3),(7,2)],5)
print(wynik)