-- 1. Podać liczbę wszystkich pracowników.
select count(*) from pracownik;
-- 2. Podać li czbę pracowników otrzymujących premię.
select count(*) from pracownik where premia is not null;
-- 3. Podać średnią pensję na każdym stanowisku. Kolumnie ze średnią pensją nadać etykietę
--    ŚREDNIA PENSJA. Dane posortować malejąco względem średniej pensji.
select stanowisko,round(avg(pensja),2) as "Średnia pensja" from pracownik group by stanowisko;
-- 4. Podać nazwę miejscowości i liczbę klientów z tej miejscowości.
select miejscowosc,count(id_pracownika) from pracownik_personalia group by miejscowosc;
-- 5. Podać nazwisko pracownika i liczbę numerów jego telefonów.
select nazwisko,count(telefon) from pracownik_personalia group by id_pracownika,nazwisko;
-- 6. Podać różnicę pomiędzy maksymalną i minimalną pensją w dziale SPRZEDAZ.
--    Wypisać również nazwę działu.
select nazwa,max(pensja)-min(pensja) from pracownik p, dzial d where p.id_dzialu = d.ID_DZIALU and nazwa = 'Sprzedaz' group by nazwa;
-- 7. Podać nazwę każdego działu i liczbę jego pracowników. Wypisać również lokalizację działu.
select nazwa,count(id_pracownika),miejscowosc || ulica || numer from pracownik p,dzial d where p.id_dzialu = d.id_dzialu group by nazwa,miejscowosc,ulica,numer;
-- 8. Podać nazwę działu i liczbę różnych stanowisk obsadzanych w tym dziale.
select nazwa,count(distinct stanowisko) from pracownik p, dzial d where p.id_dzialu = d.id_dzialu group by nazwa;
-- 9. Podać nazwę działu, stanowisko obsadzane w tym dziale i liczbę pracowników
--    pracujących w tym dziale na tym stanowisku.
select nazwa,stanowisko,count(id_pracownika) from pracownik p, dzial d where p.id_dzialu = d.id_dzialu group by nazwa,stanowisko;
-- 10. Podać nazwy towarów, które zostały zamówione częściej niż 10 razy.
--     Wziąć pod uwagę zamówienia z pierwszego półrocza roku 2010.
select nazwa from zamowienie_szczegoly zs,towar t,zamowienie z where zs.nr_towaru = t.NR_TOWARU and z.ID_ZAMOWIENIA = zs.ID_ZAMOWIENIA and z.data between to_date('2010-01-01','YYYY-MM-DD') and  to_date('2010-06-30','YYYY-MM-DD') group by t.nazwa having count(zs.NR_TOWARU) > 10;
-- 11. Podać nazwiska klientów, którzy co najmniej raz złożyli zamówienia
--     na sumę większą niż 1000.
select k.nazwisko from 
klient k, zamowienie z, towar t,zamowienie_szczegoly zs 
where 
k.ID_KLIENTA = z.ID_KLIENTA 
and 
t.NR_TOWARU = zs.nr_towaru
and
z.ID_ZAMOWIENIA = zs.id_zamowienia
group by k.NAZWISKO,z.ID_ZAMOWIENIA
having sum(t.cena * zs.ilosc) > 1000;
