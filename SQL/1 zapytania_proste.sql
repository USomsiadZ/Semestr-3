-- 1. Podać imię i nazwisko każdego pracownika. Dane posortować względem nazwiska (rosnąco) i imienia (malejąco).
select imie,
       nazwisko
  from pracownik_personalia
 order by nazwisko asc,
          imie desc;

-- 2. Podać imiona, nazwiska i nipy pracowników, których nipy zaczyna się od cyfr 15 (a nazwisko kończy się na ski).
select imie,
       nazwisko,
       nip
  from pracownik_personalia
 where nip like '15%'
   and nazwisko like '%ski';

-- 3. Wypisać identyfikator pracownika i jego zarobki (pensja + premia). Nadać zarobkom etykietę zarobki.
select id_pracownika,
       pensja + premia as zarobki
  from pracownik;

-- 4. Podać imiona, nazwiska i stanowiska pracowników, którzy otrzymują premię.
select imie,
       nazwisko,
       stanowisko
  from pracownik_personalia pp,
       pracownik p
 where p.id_pracownika = pp.id_pracownika
   and premia is not null;

-- 5. Podać identyfikatory i pensje pracowników, których stopień wynagrodzenia jest równy 1 lub 2.
select id_pracownika,
       pensja
  from pracownik p,
       przedzial_zarobkow pz
 where pensja between dolna_granica and gorna_granica
   and id_przedzialu in ( 1,
                          2 );

-- 6. Podać imiona, nazwiska i pensje pracowników, których stopień wynagrodzenia jest równy 1 lub 2.
select imie,
       nazwisko,
       pensja
  from pracownik p,
       przedzial_zarobkow pz,
       pracownik_personalia pp
 where pensja between dolna_granica and gorna_granica
   and id_przedzialu in ( 1,
                          2 )
   and pp.id_pracownika = p.id_pracownika;
-- 7. Podać listę stanowisk w każdym dziale (bez powtórzeń). Należy wypisać nazwę działu i stanowisko.
select distinct d.nazwa,
                stanowisko
  from pracownik p,
       dzial d
 where p.id_dzialu = d.id_dzialu;
-- 8. Podać nazwiska osób pracujących na stanowisku informatyk w dziale Produkcja.
select nazwisko
  from pracownik_personalia pp,
       pracownik p,
       dzial d
 where pp.id_pracownika = p.id_pracownika
   and d.id_dzialu = p.id_dzialu
   and nazwa = 'Informatyka';
-- 9. Podać nazwę każdego działu i pensje wypłacane w tym dziale.
select nazwa,pensja from dzial d,pracownik p where d.ID_DZIALU = p.id_dzialu(+);
-- 10. Podać nazwę działu i nazwę dostawcy, którego dostawa była przyjmowana przez pracownika tego działu.
select distinct d.nazwa,dp.nazwa from dostawca dp,dostawa dd,dzial d,pracownik p where dd.id_dostawcy = dp.id_dostawcy and dd.id_pracownika = p.ID_PRACOWNIKA and p.id_dzialu = d.ID_DZIALU;