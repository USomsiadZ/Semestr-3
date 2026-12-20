#!/bin/bash
set -e
systemctl --user start oracle-studia-db.service
docker exec -i -w /makieta oracle-studia sqlplus -s student/student@//localhost/FREEPDB1 <<SQL
@usun.sql
@schemat.sql
@dane.sql
exit
SQL
