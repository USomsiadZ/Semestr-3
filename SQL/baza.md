# Schemat bazy do zadań SQL

Dialekt to Oracle SQL. Korzystaj z nazw tabel i kolumn z poniższego schematu. Numery i treść zadań są w [zapytania_proste.sql](zapytania_proste.sql) i [zlozone.sql](zlozone.sql).

## Tabele

| Tabela | Co przechowuje |
| --- | --- |
| `DZIAL` | Nazwy i dane kontaktowe działów |
| `PRACOWNIK_PERSONALIA` | Dane osobowe i kontaktowe pracowników |
| `PRACOWNIK` | Stanowisko, wynagrodzenie, dział, przełożonego i datę zatrudnienia |
| `PRZEDZIAL_ZAROBKOW` | Numery stopni wynagrodzenia oraz dolne i górne granice przedziałów |
| `PRODUKT` | Produkty używane jako składniki towarów oraz ich stan ilościowy |
| `DOSTAWCA` | Dane dostawców produktów |
| `DOSTAWA` | Dostarczony produkt, dostawcę, pracownika przyjmującego dostawę, datę, ilość i cenę |
| `TOWAR` | Towary, ich modele, rok produkcji, ilość i cenę |
| `TOWAR_SKLAD` | Produkty wchodzące w skład towaru i ich ilości |
| `PRODUKCJA` | Dane produkcji towaru, terminy, budżet i limit pracowników |
| `PRACOWNIK_PRODUKCJA` | Przydział pracownika do produkcji, okres pracy, stawkę i liczbę godzin |
| `KLIENT` | Dane osobowe i kontaktowe klientów |
| `ZAMOWIENIE` | Klienta, pracownika obsługującego zamówienie, datę i pole płatności |
| `ZAMOWIENIE_SZCZEGOLY` | Pozycje zamówienia, ilość towaru i upust |

## Łączenia przydatne w zadaniach

- Dane osobowe i stanowisko łączy `PRACOWNIK.id_pracownika = PRACOWNIK_PERSONALIA.id_pracownika`. Ta kolumna w `PRACOWNIK` jest kluczem głównym i jednocześnie kluczem obcym.
- Pracownik i dział łączą się przez `PRACOWNIK.id_dzialu = DZIAL.id_dzialu`.
- Pracownik i przełożony wymagają dwóch aliasów tabeli `PRACOWNIK` z warunkiem `p.id_przelozonego = prz.id_pracownika`. To powiązanie wynika z zapytań, a skrypt pozostawia `id_przelozonego` bez ograniczenia FK.
- Stopień wynagrodzenia wyznacza `p.pensja BETWEEN z.dolna_granica AND z.gorna_granica`, gdzie `z` oznacza `PRZEDZIAL_ZAROBKOW`. Na stopnie 1 i 2 filtruje się przez `z.id_przedzialu IN (1, 2)`.
- Dział i dostawca łączą się łańcuchem `DZIAL → PRACOWNIK → DOSTAWA → DOSTAWCA`, kolejno po `id_dzialu`, `id_pracownika` i `id_dostawcy`.

## Definicje tabel (DDL)

Źródłem jest skrypt tworzący schemat ćwiczeniowy z historii Oracle SQL Developer. Poniższy blok zawiera wszystkie definicje tabel i ograniczenia z tego skryptu.

```sql
create table dzial
(id_dzialu number(1) primary key,
nazwa varchar2(20),
ulica varchar2(20),
numer varchar2(10),
kod number(5),
miejscowosc varchar2(20),
telefon varchar2(9)
);

create table pracownik_personalia
(id_pracownika number(3) primary key,
imie varchar2(10) not null,
nazwisko varchar2(20) not null,
nip number(10),
ulica varchar2(20),
numer varchar2(10),
kod number(5),
miejscowosc varchar2(20),
telefon varchar2(9)
);

create table pracownik
(id_pracownika number(3) primary key,
stanowisko varchar(20),
pensja number(7,2),
premia number(6,2),
id_przelozonego number(3),
data_zatrudnienia date,
id_dzialu number(2) references dzial(id_dzialu)
);

alter table pracownik add constraint f_k_1 foreign key(id_pracownika) references pracownik_personalia(id_pracownika);

create table przedzial_zarobkow
(id_przedzialu number(1) primary key,
 dolna_granica number(5),
 gorna_granica number(5)
 );

create table produkt
(nr_produktu number(3) primary key,
nazwa varchar2(20) not null,
typ varchar2(20),
ilosc number(7,3)
);

create table dostawca
(id_dostawcy number(3) primary key,
nazwa varchar2(20) not null,
nip number(10),
ulica varchar2(20),
numer varchar2(10),
kod number(5),
miejscowosc varchar2(20),
telefon varchar2(9)
);

create table dostawa
(id_dostawcy number(3) references dostawca(id_dostawcy),
nr_produktu number(3) references produkt(nr_produktu),
id_pracownika number(3) references pracownik(id_pracownika),
data date,
ilosc number(7,3),
cena number(7,2),
primary key (id_dostawcy,nr_produktu,data)
);

create table towar
(nr_towaru number(3) primary key,
nazwa varchar2(20) not null,
model varchar2(20),
rok_produkcji number(2),
ilosc number(7,3),
cena number(7,2)
);

create table towar_sklad
(nr_towaru number(3) references towar(nr_towaru) on delete cascade,
nr_produktu number(3) references produkt(nr_produktu),
ilosc number(2),
primary key (nr_towaru, nr_produktu)
);

create table produkcja
(nr_towaru number(3) primary key,
 opis varchar(40),
 poczatek date,
 koniec date,
 budzet number(8,2),
 maks_liczba_prac number(2)
);

alter table produkcja add constraint f_k_2 foreign key(nr_towaru) references towar(nr_towaru);

create table pracownik_produkcja
(nr_towaru number(3) references produkcja(nr_towaru) on delete cascade,
 id_pracownika number(3) references pracownik(id_pracownika),
 poczatek date,
 koniec date,
 stawka number(8,2),
 liczba_godzin number(3),
 primary key(nr_towaru, id_pracownika)
);

create table klient
(id_klienta number(7) primary key,
imie varchar2(10),
nazwisko varchar2(20) not null,
nip number(10),
ulica varchar2(20),
numer varchar2(10),
kod number(5),
miejscowosc varchar2(20),
telefon varchar2(9)
);

create table zamowienie
(id_zamowienia number(8) primary key,
id_klienta number(7) references klient(id_klienta),
id_pracownika number(3) references pracownik(id_pracownika),
data date,
platnosc number(1) check(platnosc in (0,1))
);

create table zamowienie_szczegoly
(id_zamowienia number(8) references zamowienie(id_zamowienia),
nr_towaru number(3) references towar(nr_towaru),
ilosc number(3),
upust number(2),
primary key (id_zamowienia,nr_towaru)
);
```
