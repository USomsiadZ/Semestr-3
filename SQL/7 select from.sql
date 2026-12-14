-- 1. Podać nazwisko pracownika i liczbę osób pracujących na tym stanowisku, co ten pracownik (pod warunkiem że liczba ta jest większa niż 5). Dane posortować malejąco względem liczby pracowników.

select nazwisko,
       (
          select count(id_pracownika)
            from pracownik p2
           where p.stanowisko = p2.stanowisko
       ) as liczba
  from pracownik p,
       pracownik_personalia pp
 where p.id_pracownika = pp.id_pracownika
   and (
   select count(id_pracownika)
     from pracownik p2
    where p.stanowisko = p2.stanowisko
) > 5
 order by 2 desc;
-- 2. Sprawdzić dla każdego działu, jaki procent wszystkich pracowników stanowią pracownicy tego działu. Podać nazwę działu i procent.
select nazwa,count(id_pracownika) * 100 / (select count(id_pracownika)  from pracownik)|| '%'  from dzial d,pracownik p where p.id_dzialu = d.id_dzialu group by nazwa;

-- 3. Podać procent wykorzystania budżetu na produkcję towarów.
select round((
   select sum(stawka * liczba_godzin)
     from pracownik_produkcja
) * 100 / (select sum(budzet) from produkcja),2) || '%'
from dual;

-- 4. Podać nazwisko pracownika i nazwę towaru, przy produkcji którego pracował jego dział w największej liczbie osób.


-- Podzapytania w klauzuli FROM

-- 5. Podać nazwisko pracownika i jego pensję, jeżeli zarabia on najwięcej na swoim stanowisku.
select nazwisko,pensja from (select stanowisko,max(pensja) as maks 
from pracownik p group by stanowisko) m,
pracownik p,pracownik_personalia pp where p.stanowisko = m.stanowisko and p.pensja = m.maks and p.id_pracownika = pp.ID_PRACOWNIKA;

select stanowisko,max(pensja) from pracownik p group by stanowisko;

-- 6. Spośród dostawców, którzy dostarczyli co najmniej 5 produktów, wybrać tych, którzy byli obsługiwani kiedykolwiek przez pracownika zatrudnionego najpóźniej. Podać nazwę dostawcy.


select id_dostawcy from dostawa;
-- 7. Treść zadania 3.
-- 3. Podać procent wykorzystania budżetu na produkcję towarów.


-- 8. Podać nazwiska, stanowiska i pensje pracowników,