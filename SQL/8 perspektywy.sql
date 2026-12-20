-- 1. Utworzyć perspektywę o nazwie pracownik_dane na podstawie zapytania wypisującego imię, nazwisko, stanowisko i pensję pracownika. Korzystając z utworzonej perspektywy, wpisać dane pracowników, którzy zarabiają powyżej średniej.
create view pracownik_dane as select imie,nazwisko,stanowisko,pensja from pracownik p,pracownik_personalia pp where pp.id_pracownika = p.id_pracownika;
select * from pracownik_dane where pensja > (select avg(pensja) from pracownik_dane);

-- 2. Utworzyć perspektywę wypisującą imię i nazwisko przełożonego oraz jego podwładnego (nazwy pól: przelozony_imie, przelozony_nazwisko, podwladny_imie, podwladny_nazwisko).
create view pd2 as 
select pp1.imie as przelozony_imie ,pp1.nazwisko as przelozony_nazwisko ,pp2.imie as podwladny_imie,pp2.nazwisko podwladny_nazwisko 
from pracownik p1,pracownik p2, pracownik_personalia pp1,pracownik_personalia pp2  
where p2.id_przelozonego = p1.id_pracownika and p1.id_pracownika = pp1.id_pracownika and p2.id_pracownika = pp2.id_pracownika;

-- 3. Podać imiona i nazwiska przełożonych, którzy mają więcej niż trzech podwładnych. Wykorzystać perspektywę z zadania 2.
select przelozony_imie,przelozony_nazwisko from pd2 group by przelozony_nazwisko,przelozony_imie having count(*) > 3;

-- 4. Utworzyć perspektywę, która dla każdego stanowiska wyznaczy maksymalną pensję.
create view pd3 as select stanowisko,max(pensja) as max_pensja from pracownik p group by stanowisko;
drop view pd3;
select * from pd3;
-- 5. Podać stanowisko, na którym jest wypłacana maksymalna pensja. Wykorzystać perspektywę z zadania 4.
select stanowisko from pd3 where max_pensja=(select max(max_pensja) from pd3);

-- 6. Podać stanowisko, nazwisko i pensję pracownika zarabiającego najwięcej na swoim stanowisku (pod warunkiem że jest tylko jeden taki pracownik na danym stanowisku). Wykorzystać perspektywę z zadania 4.
select p.stanowisko,pp.nazwisko,p.pensja from pd3,pracownik_personalia pp,pracownik p where p.pensja = pd3.max_pensja and p.stanowisko = pd3.stanowisko and pp.id_pracownika = p.id_pracownika and 
(select count(*) from pracownik p2 where p2.stanowisko = p.stanowisko and p2.pensja = pd3.max_pensja) = 1 group by p.stanowisko,pp.nazwisko,p.pensja;
--having count(p.pensja) = 1;

-- 7. Sprawdzić dla każdego klienta, jaki procent dochodów firmy w danym miesiącu stanowią jego zakupy. Podać imię i nazwisko klienta oraz procent. Wykorzystać odpowiednie perspektywy.
-- % udziału w zakupach przez klienta
drop view pd5;
drop view pd6;
create view pd5 as
select to_char(z.data,'YYYY-MM') as miesiac,k.id_klienta as id,sum(zsz.ilosc * t.cena) as ilosc_towaru from klient k,towar t,zamowienie z,zamowienie_szczegoly zsz where k.id_klienta = z.id_klienta and zsz.id_zamowienia = z.id_zamowienia and zsz.nr_towaru = t.nr_towaru group by to_char(z.data,'YYYY-MM'),k.id_klienta;
create view pd6 as
select to_char(z.data,'YYYY-MM') as miesiac,sum(zsz.ilosc * t.cena) as wszystko from towar t,zamowienie_szczegoly zsz,zamowienie z where t.nr_towaru = zsz.nr_towaru and z.id_zamowienia = zsz.id_zamowienia group by to_char(z.data,'YYYY-MM');
select pd5.miesiac,id,round(ilosc_towaru / wszystko * 100,2) || ' % ' from pd5,pd6 where pd6.miesiac = pd5.miesiac;