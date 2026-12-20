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
