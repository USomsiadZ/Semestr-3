substr(string,start od 1,koniec łącznie
length(nazwisko))
'&Nazwisko'
to_char(data_zatrudnienia,'DAY')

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

where nazwa <> 'produkt' -> nazwa jest różna od produkt


GROUP BY d.nazwa
HAVING COUNT(*) = 5

Liczy wiersze w każdej grupie i zostawia tylko te które mają 5