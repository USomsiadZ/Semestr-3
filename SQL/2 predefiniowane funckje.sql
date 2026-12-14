-- 1. Wypisać imię, nazwisko i stanowisko pracownika według następującego wzorca:
--    Pracownik imie nazwisko jest zatrudniony na stanowisku stanowisko.
select 'Pracownik '
       || imie
       || ' '
       || nazwisko
       || ' jest zatrudniony na stanowisku '
       || stanowisko as zatrudnienie
  from pracownik p,
       pracownik_personalia pp
 where pp.id_pracownika = p.id_pracownika;
-- 2. Przekształcić zapytanie z zadania 1 tak, aby imię i nazwisko były wypisywane wielkimi literami,
--    a stanowisko zaczynało się wielką literą.
select 'Pracownik '
       || upper(imie)
       || ' '
       || upper(nazwisko)
       || ' jest zatrudniony na stanowisku '
       || initcap(stanowisko) as zatrudnienie
  from pracownik p,
       pracownik_personalia pp
 where pp.id_pracownika = p.id_pracownika;
-- 3. Podać imię i nazwisko pracownika oraz cztery pierwsze litery nazwy jego działu.
--    Skróconą nazwę działu wypisać wielkimi literami. Skrót działu księgowości zastąpić skrótem KSIG.
select imie,
       nazwisko,
       replace(
          substr(
             nazwa,
             1,
             4
          ),
          'Ksie',
          'KSIG'
       ) as praca
  from pracownik_personalia pp,
       pracownik p,
       dzial d
 where pp.id_pracownika = p.id_pracownika
   and p.id_dzialu = d.id_dzialu;
-- 4. Podać listę imion i nazwisk pracowników w porządku od najkrótszego do najdłuższego nazwiska.
select imie,
       nazwisko
  from pracownik_personalia
 order by length(nazwisko) desc;
-- 5. Podać pensję, datę zatrudnienia i nazwę działu pracownika, którego nazwisko jest parametrem zapytania.
--    Przekształcić zapytanie tak, aby wielkość liter wpisywanego nazwiska mogła być dowolna.
select pensja,
       data_zatrudnienia,
       nazwa
  from pracownik p,
       dzial d,
       pracownik_personalia pp
 where pp.id_pracownika = p.id_pracownika
   and d.id_dzialu = p.id_dzialu
   and upper(nazwisko) = upper('&Nazwisko');
-- 6. Podać imię i nazwisko pracownika oraz:
--    1. dzień tygodnia, w którym został zatrudniony;
--    2. datę i godzinę jego zatrudnienia w formacie:
--       numer_dnia nazwa_miesiąca numer_roku godzina:minuta:sekunda.
select imie,
       nazwisko,
       to_char(
          data_zatrudnienia,
          'DAY'
       )
  from pracownik p,
       pracownik_personalia pp
 where pp.id_pracownika = p.id_pracownika;
select imie,
       nazwisko,
       to_char(
          data_zatrudnienia,
          'DD MONTH YYYY HH:MM:SS'
       )
  from pracownik p,
       pracownik_personalia pp
 where pp.id_pracownika = p.id_pracownika;
-- 7. Podać imiona, nazwiska i nipy pracowników, których nipy zaczynają się od cyfr 15.
select imie,
       nazwisko,
       nip
  from pracownik p,
       pracownik_personalia pp
 where substr(
   nip,
   9,
   10
) = 15;
-- 8. Podać identyfikatory przełożonego i jego podwładnego oraz różnicę pomiędzy datami ich zatrudnienia
--    wyrażoną w:
--    1. dniach;
--    2. miesiącach;
--    3. latach.
select p.id_pracownika as kierownik,
       pp.id_pracownika as pracownik,
       pp.data_zatrudnienia - p.data_zatrudnienia as "DNI",
       round(
          (pp.data_zatrudnienia - p.data_zatrudnienia) / 30,
          2
       ) as "Miesiące",
       round(
          (pp.data_zatrudnienia - p.data_zatrudnienia) / 365,
          2
       ) as "Lata"
  from pracownik p,
       pracownik pp
 where p.id_pracownika = pp.id_przelozonego;
-- 9. W zapytaniu z zadania 8 zastąpić identyfikatory pracowników ich nazwiskami.
select ppk.imie
       || ' '
       || ppk.nazwisko as kierownik,
       pp.imie
       || ' '
       || pp.nazwisko as pracownik,
       p.data_zatrudnienia - pk.data_zatrudnienia as "DNI",
       round(
          (p.data_zatrudnienia - pk.data_zatrudnienia) / 30,
          2
       ) as "Miesiące",
       round(
          (p.data_zatrudnienia - pk.data_zatrudnienia) / 365,
          2
       ) as "Lata"
  from pracownik p,
       pracownik pk,
       pracownik_personalia pp,
       pracownik_personalia ppk
 where p.id_przelozonego = pk.id_pracownika
   and pp.id_pracownika = p.id_pracownika
   and ppk.id_pracownika = pk.id_pracownika;
-- 10. Dokonać symulacji zwiększenia pensji pracowników w następujący sposób:
--     o 20%, gdy pensja jest nie większa niż 2500,
--     o 10%, gdy pensja jest nie większa niż 3500,
--     o 5% w pozostałym przypadku.
select id_pracownika,
       pensja as stara,
       case
          when pensja <= 2500 then
             pensja * 1.20
          when pensja <= 3500 then
             pensja * 1.10
          else
             pensja * 1.05
       end as nowa
  from pracownik;