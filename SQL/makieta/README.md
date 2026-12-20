# Makieta bazy do zadań SQL

Baza Oracle 23ai Free działa na `lenovo-server` w kontenerze `oracle-studia`, katalog `~/projekty/oracle-studia`. Schemat pochodzi z `../baza.md`, a dane testowe są wygenerowane i dobrane tak, żeby zadania z plików `1`–`8` zwracały wyniki.

Baza włącza się sama przy pierwszym połączeniu, co trwa około 20 s. Wyłącza się po godzinie bez żadnego zapytania. Otwarte, ale nieużywane połączenie nie podtrzymuje bazy.

## Połączenie z MacBooka

1. Otwórz tunel i zostaw go włączony: `ssh -N -L 1521:127.0.0.1:1521 lenovo-server`.
2. W SQL Developerze utwórz połączenie: użytkownik `student`, hasło `student`, host `localhost`, port `1521`, Service name `FREEPDB1`.

## Obsługa na lenovo-server

- Instalacja od zera (kontener i unity systemd): `./instaluj.sh`.
- Przywrócenie danych po własnych zmianach: `./reset.sh`.
- Ręczne wyłączenie: `systemctl --user stop oracle-studia-db.service`.
- Po zmianie plików tutaj skopiuj je na serwer: `rsync -a ./ lenovo-server:projekty/oracle-studia/`, potem `ssh lenovo-server ~/projekty/oracle-studia/reset.sh`.

## Różnice względem bazy uczelni

Struktura tabel jest taka sama, ale dane są fikcyjne. Wyniki zapytań będą inne niż na zajęciach. Nazwy działów (`Informatyka`, `Produkcja`, `Sprzedaz`, `Ksiegowosc`…) i stanowisk (`prezes`, `informatyk`, `robotnik`…) dobrano na podstawie rozwiązań w repo.
