#!/bin/bash
set -u
LIMIT="${ORACLE_BEZCZYNNOSC:-3600}"
STAN="$HOME/.local/state/oracle-studia/aktywnosc"
systemctl --user is-active -q oracle-studia-db.service || exit 0
teraz=$(date +%s)
min=$(docker exec -i oracle-studia sqlplus -s / as sysdba <<'SQL' | tr -d '[:space:]'
set heading off feedback off pagesize 0
select nvl(min(last_call_et), -1) from v$session where type = 'USER' and username = 'STUDENT';
exit
SQL
)
[[ "$min" =~ ^-?[0-9]+$ ]] || exit 0
[ -f "$STAN" ] || touch "$STAN"
ostatnio=$(stat -c %Y "$STAN")
if [ "$min" -ge 0 ]; then
  akt=$((teraz - min))
  if [ "$akt" -gt "$ostatnio" ]; then
    touch -d "@$akt" "$STAN"
    ostatnio=$akt
  fi
fi
if [ $((teraz - ostatnio)) -ge "$LIMIT" ]; then
  echo "brak zapytań od $((teraz - ostatnio)) s, wyłączam bazę"
  systemctl --user stop oracle-studia-db.service
fi
