-- 1. Podać nazwy produktów, których typ jest taki sam, jak produktu o nazwie produkt_1.
select nazwa from produkt where typ = (select typ from produkt where nazwa='produkt_1');
-- 2. Podać nazwiska pracowników, którzy zostali zatrudnieni wcześniej niż prezes.
select nazwisko from pracownik_personalia pp,pracownik p where p.ID_PRACOWNIKA = pp.ID_PRACOWNIKA and data_zatrudnienia < (select data_zatrudnienia from pracownik p1 where lower(stanowisko)='prezes');
select distinct stanowisko from pracownik;
-- 3. Wypisać nazwiska pracowników zarabiających powyżej średniej pensji.
select nazwisko from pracownik p,pracownik_personalia pp where p.id_pracownika = pp.id_pracownika and pensja > (select avg(pensja) from pracownik);
-- 4. Podać nazwisko i datę zatrudnienia najdłużej pracującego pracownika.
select nazwisko,data_zatrudnienia from pracownik p,pracownik_personalia pp where p.id_pracownika = pp.id_pracownika and data_zatrudnienia = (select min(data_zatrudnienia) from pracownik);
-- 5. Podać listę tych stanowisk, dla których średnia pensja jest większa niż ogólna średnia pensja.
select distinct stanowisko from pracownik where pensja > (select avg(pensja) from pracownik);
select distinct stanowisko from pracownik;
-- 6. Podać nazwę działu, w którym pracuje największa liczba pracowników.
select d.nazwa from dzial d,pracownik p where p.id_dzialu = d.ID_DZIALU group by d.nazwa having count(*) = (select max(count (*)) from pracownik group by id_dzialu);
-- 7. Wypisać nazwiska pracowników zarabiających mniej niż średnia pensja na ich stanowisku.
-- Wypisuje nazwisko osób które pracują za mniej niż średna stanowiska
select nazwisko from pracownik p,pracownik_personalia pp where p.id_pracownika = pp.id_pracownika and pensja < (select avg(pensja) from pracownik p2 where p.stanowisko = p2.stanowisko);
-- 8. Podać nazwiska pracowników, którzy zostali zatrudnieni wcześniej niż ich przełożony.
select pp.nazwisko from pracownik p,pracownik p2,pracownik_personalia pp where p.id_przelozonego = p2.ID_PRACOWNIKA and p.DATA_ZATRUDNIENIA < p2.data_zatrudnienia and p.id_pracownika = pp.id_pracownika;
-- 9. Podać nazwy działów, nazwiska i pensje pracowników zarabiających najwięcej w tych działach.
select d.nazwa,pp.nazwisko,p.pensja from pracownik p,dzial d,pracownik_personalia pp where p.id_pracownika = pp.id_pracownika and p.id_dzialu = d.ID_DZIALU and pensja = (select max(pensja) from pracownik p2 where p2.id_dzialu = p.id_dzialu);
-- 10. Wypisać nazwy towarów, których produkcja przekroczyła budżet.
--


--Powtórka
--6