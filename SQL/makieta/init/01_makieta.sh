#!/bin/bash
cd /makieta
sqlplus -s "${APP_USER}/${APP_USER_PASSWORD}@//localhost/FREEPDB1" <<SQL
whenever sqlerror exit failure
@schemat.sql
@dane.sql
exit
SQL
