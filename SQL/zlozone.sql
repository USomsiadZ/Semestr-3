--Podać nazwy produktów, których typ jest taki sam, jak produktu o nazwie produkt_1.
select nazwa
  from produkt
 where typ = (
   select typ
     from produkt
    where nazwa = 'produkt_1'
);

--Podać nazwiska pracowników, którzy zostali zatrudnieni wcześniej niż prezes.
select pp.nazwisko
  from pracownik p,
       pracownik_personalia pp
 where data_zatrudnienia < (
      select data_zatrudnienia
        from pracownik
       where lower(stanowisko) = 'prezes'
   )
   and p.id_pracownika = pp.id_pracownika;

--Wypisać nazwiska pracowników zarabiających powyżej średniej pensji
select pp.nazwisko
  from pracownik p,
       pracownik_personalia pp
 where pensja > (
      select avg(pensja)
        from pracownik
   )
   and p.id_pracownika = pp.id_pracownika;

--Podać nazwisko i datę zatrudnienia najdłużej pracującego pracownika
select nazwisko,
       data_zatrudnienia
  from pracownik p,
       pracownik_personalia pp
 where data_zatrudnienia = (
      select max(data_zatrudnienia)
        from pracownik
   )
   and p.id_pracownika = pp.id_pracownika;

--Podać listę tych stanowisk, dla których średnia pensja jest większa niż ogólna średnia pensja
select stanowisko
  from pracownik
 group by stanowisko
having ( avg(pensja) > (
   select avg(pensja)
     from pracownik
) );
--Podać nazwę działu, w którym pracuje największa liczba pracowników.
select d.nazwa
  from dzial d,
       pracownik p
 where p.id_dzialu = d.id_dzialu
 group by d.id_dzialu,
          d.nazwa
having count(*) = (
   select max(count(*))
     from pracownik p2,
          dzial d2
    where p2.id_dzialu = d2.id_dzialu
    group by d2.id_dzialu
);
--Wypisać nazwiska pracowników zarabiających mniej niż średnia pensja na ich stanowisku
select pp.nazwisko
  from pracownik p,
       pracownik_personalia pp
 where p.id_pracownika = pp.id_pracownika
   and p.pensja < (
   select avg(p2.pensja)
     from pracownik p2
    where p2.stanowisko = p.stanowisko
);
--Podać nazwiska pracowników, którzy zostali zatrudnieni wcześniej niż ich przełożony.
select pp.nazwisko
  from pracownik p,
       pracownik p2,
       pracownik_personalia pp
 where p.data_zatrudnienia < p2.data_zatrudnienia
   and p.id_przelozonego = p2.id_pracownika
   and p.id_pracownika = pp.id_pracownika;